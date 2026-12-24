using System;

namespace Tren.Core.Safety
{
    public enum DerailmentState
    {
        Normal,
        OverspeedWarning,
        Derailed
    }

    public sealed class DerailedEventArgs : EventArgs
    {
        public DerailedEventArgs(double speedKmh, double limitKmh, double overspeedSeconds)
        {
            SpeedKmh = speedKmh;
            LimitKmh = limitKmh;
            OverspeedSeconds = overspeedSeconds;
        }

        public double SpeedKmh { get; }
        public double LimitKmh { get; }
        public double OverspeedSeconds { get; }
    }

    /// <summary>
    /// Derailment rule: speed above the segment limit by more than 15% for more than 3 s derails the train.
    /// Any speed above the limit (but not yet derailed) is only an OverspeedWarning.
    /// The timer resets as soon as speed drops back to at most limit + 15%.
    /// Derailed is latched until Reset().
    /// </summary>
    public sealed class DerailmentMonitor
    {
        public const double DerailTolerance = 0.15;
        public const double DerailDelaySeconds = 3.0;

        public DerailmentState State { get; private set; } = DerailmentState.Normal;

        /// <summary>Seconds spent continuously above limit + 15%.</summary>
        public double SevereOverspeedSeconds { get; private set; }

        public event EventHandler<DerailedEventArgs> Derailed;

        public DerailmentState Update(double speedKmh, double limitKmh, double deltaTime)
        {
            if (deltaTime < 0) throw new ArgumentOutOfRangeException(nameof(deltaTime));
            if (State == DerailmentState.Derailed) return State;

            double speed = Math.Abs(speedKmh);
            // Small epsilon so that exactly +15% (e.g. 115 on a 100 limit) is not severe due to rounding.
            bool severe = speed > limitKmh * (1.0 + DerailTolerance) + 1e-9;

            if (severe)
            {
                SevereOverspeedSeconds += deltaTime;
                if (SevereOverspeedSeconds > DerailDelaySeconds)
                {
                    State = DerailmentState.Derailed;
                    Derailed?.Invoke(this, new DerailedEventArgs(speed, limitKmh, SevereOverspeedSeconds));
                    return State;
                }
            }
            else
            {
                SevereOverspeedSeconds = 0;
            }

            State = speed > limitKmh ? DerailmentState.OverspeedWarning : DerailmentState.Normal;
            return State;
        }

        /// <summary>Clears the derailed state and timer (e.g. after the crew re-rails the train).</summary>
        public void Reset()
        {
            State = DerailmentState.Normal;
            SevereOverspeedSeconds = 0;
        }
    }
}
