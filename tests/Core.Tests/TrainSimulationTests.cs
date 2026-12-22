using System;
using NUnit.Framework;
using Tren.Core.Train;

namespace Tren.Core.Tests
{
    public class TrainSimulationTests
    {
        private const double Dt = 0.1;

        private static void Run(TrainSimulation sim, TrainInput input, double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds / Dt); i++) sim.Step(input, Dt);
        }

        [Test]
        public void FullThrottle_FromStandstill_Accelerates()
        {
            var sim = new TrainSimulation();
            Run(sim, new TrainInput(1, 0), 10);
            Assert.Greater(sim.State.Speed, 0);
            Assert.Greater(sim.State.Distance, 0);
        }

        [Test]
        public void Brake_StopsMovingTrain()
        {
            var sim = new TrainSimulation(state: new TrainState { Speed = 20 });
            Run(sim, new TrainInput(0, 1), 60);
            Assert.AreEqual(0, sim.State.Speed);
        }

        [Test]
        public void Uphill_IsSlowerThanFlat()
        {
            var flat = new TrainSimulation();
            var uphill = new TrainSimulation();
            Run(flat, new TrainInput(1, 0, 0), 20);
            Run(uphill, new TrainInput(1, 0, 2), 20);
            Assert.Less(uphill.State.Speed, flat.State.Speed);
        }

        [Test]
        public void Speed_NeverNegative_UnderBrakeOrSteepUphill()
        {
            var sim = new TrainSimulation(state: new TrainState { Speed = 1 });
            for (int i = 0; i < 200; i++)
            {
                sim.Step(new TrainInput(0, 1, 10), Dt);
                Assert.GreaterOrEqual(sim.State.Speed, 0);
            }
            Assert.AreEqual(0, sim.State.Speed);
        }

        [Test]
        public void Friction_SlowsCoastingTrain()
        {
            var sim = new TrainSimulation(state: new TrainState { Speed = 20 });
            Run(sim, new TrainInput(0, 0), 10);
            Assert.Less(sim.State.Speed, 20);
        }

        [Test]
        public void NegativeDeltaTime_Throws()
        {
            var sim = new TrainSimulation();
            Assert.Throws<ArgumentOutOfRangeException>(() => sim.Step(new TrainInput(1, 0), -0.1));
        }
    }
}
