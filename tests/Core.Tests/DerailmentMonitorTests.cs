using NUnit.Framework;
using Tren.Core.Safety;

namespace Core.Tests
{
    public class DerailmentMonitorTests
    {
        private const double Limit = 100.0;

        private static void Run(DerailmentMonitor m, double speed, double seconds, double step = 0.1)
        {
            int steps = (int)System.Math.Round(seconds / step);
            for (int i = 0; i < steps; i++) m.Update(speed, Limit, step);
        }

        [Test]
        public void BelowLimit_IsNormal()
        {
            var m = new DerailmentMonitor();
            Run(m, 95, 10);
            Assert.AreEqual(DerailmentState.Normal, m.State);
        }

        [Test]
        public void SlightlyOverLimit_OnlyWarns_EvenForLongTime()
        {
            var m = new DerailmentMonitor();
            Run(m, 114, 30);
            Assert.AreEqual(DerailmentState.OverspeedWarning, m.State);
        }

        [Test]
        public void ExactlyFifteenPercent_DoesNotDerail()
        {
            var m = new DerailmentMonitor();
            Run(m, 115, 10);
            Assert.AreEqual(DerailmentState.OverspeedWarning, m.State);
        }

        [Test]
        public void SevereOverspeed_UnderThreeSeconds_OnlyWarns()
        {
            var m = new DerailmentMonitor();
            Run(m, 120, 2.9);
            Assert.AreEqual(DerailmentState.OverspeedWarning, m.State);
        }

        [Test]
        public void SevereOverspeed_OverThreeSeconds_DerailsWithEventOnce()
        {
            var m = new DerailmentMonitor();
            int events = 0;
            DerailedEventArgs last = null;
            m.Derailed += (s, e) => { events++; last = e; };

            Run(m, 120, 3.2);
            Run(m, 50, 2);

            Assert.AreEqual(DerailmentState.Derailed, m.State);
            Assert.AreEqual(1, events);
            Assert.AreEqual(120, last.SpeedKmh);
            Assert.AreEqual(Limit, last.LimitKmh);
            Assert.Greater(last.OverspeedSeconds, DerailmentMonitor.DerailDelaySeconds);
        }

        [Test]
        public void SlowingDown_ResetsTimer()
        {
            var m = new DerailmentMonitor();
            Run(m, 120, 2.5);
            m.Update(110, Limit, 0.1);
            Assert.AreEqual(0, m.SevereOverspeedSeconds);
            Run(m, 120, 2.5);
            Assert.AreEqual(DerailmentState.OverspeedWarning, m.State);
        }

        [Test]
        public void Reset_ClearsDerailedState()
        {
            var m = new DerailmentMonitor();
            Run(m, 130, 4);
            m.Reset();
            Assert.AreEqual(DerailmentState.Normal, m.State);
            Assert.AreEqual(0, m.SevereOverspeedSeconds);
        }
    }
}
