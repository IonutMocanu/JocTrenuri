using NUnit.Framework;
using Tren.Core.Train;

namespace Core.Tests
{
    public class EngineTests
    {
        private static EngineConfig Cfg() => new EngineConfig
        {
            FuelCapacityLiters = 100f,
            FuelPerSecondAtFullThrottle = 1f,
            AmbientTemperatureC = 20f,
            HighRevThrottle = 0.7f,
            HeatingPerSecondAtFullThrottle = 2f,
            CoolingPerSecond = 1f,
            OverheatTemperatureC = 110f,
            RecoveredTemperatureC = 90f,
            OverheatPowerFactor = 0.5f,
        };

        [Test]
        public void Consumption_IsProportionalToThrottle()
        {
            var full = new Engine(Cfg());
            var half = new Engine(Cfg());
            var idle = new Engine(Cfg());
            full.Update(1f, 10f);
            half.Update(0.5f, 10f);
            idle.Update(0f, 10f);
            Assert.That(full.FuelLiters, Is.EqualTo(90f).Within(1e-4));
            Assert.That(half.FuelLiters, Is.EqualTo(95f).Within(1e-4));
            Assert.That(idle.FuelLiters, Is.EqualTo(100f).Within(1e-4));
        }

        [Test]
        public void EmptyTank_StopsEngine_AndPowerDropsToZero()
        {
            var e = new Engine(Cfg(), initialFuelLiters: 5f);
            Assert.That(e.IsRunning, Is.True);
            e.Update(1f, 10f);
            Assert.That(e.FuelLiters, Is.EqualTo(0f));
            Assert.That(e.IsRunning, Is.False);
            Assert.That(e.PowerFactor, Is.EqualTo(0f));
            e.Update(1f, 10f);
            Assert.That(e.FuelLiters, Is.EqualTo(0f));
        }

        [Test]
        public void HighRevs_HeatEngine_UntilOverheat_ReducesPower()
        {
            var e = new Engine(Cfg(), initialFuelLiters: 100f);
            Assert.That(e.PowerFactor, Is.EqualTo(1f));
            // maneta 1.0 → +2 °C/s; de la 20 la 110 °C în 45 s
            e.Update(1f, 44f);
            Assert.That(e.IsOverheated, Is.False);
            e.Update(1f, 1f);
            Assert.That(e.TemperatureC, Is.EqualTo(110f).Within(1e-3));
            Assert.That(e.IsOverheated, Is.True);
            Assert.That(e.PowerFactor, Is.EqualTo(0.5f));
        }

        [Test]
        public void ModerateThrottle_DoesNotHeat()
        {
            var e = new Engine(Cfg());
            e.Update(0.7f, 60f);
            Assert.That(e.TemperatureC, Is.EqualTo(20f));
        }

        [Test]
        public void Cooling_ClearsOverheat_OnlyBelowRecoveryTemperature()
        {
            var e = new Engine(Cfg(), initialFuelLiters: 100f);
            e.Update(1f, 45f); // 110 °C, supraîncălzit
            Assert.That(e.IsOverheated, Is.True);
            e.Update(0.3f, 10f); // 100 °C: încă supraîncălzit (histerezis)
            Assert.That(e.IsOverheated, Is.True);
            e.Update(0.3f, 10f); // 90 °C
            Assert.That(e.IsOverheated, Is.False);
            Assert.That(e.PowerFactor, Is.EqualTo(1f));
            e.Update(0f, 1000f);
            Assert.That(e.TemperatureC, Is.EqualTo(20f));
        }
    }
}
