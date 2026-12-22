using System;

namespace Tren.Core.Train
{
    /// <summary>Comenzile mecanicului plus panta curentă (dată de apelant, din segmentul de linie).</summary>
    public struct TrainInput
    {
        /// <summary>Maneta de tracțiune, 0–1.</summary>
        public double Throttle;
        /// <summary>Frâna, 0–1.</summary>
        public double Brake;
        /// <summary>Panta în procente; pozitiv = urcare.</summary>
        public double GradePercent;

        public TrainInput(double throttle, double brake, double gradePercent = 0)
        {
            Throttle = throttle;
            Brake = brake;
            GradePercent = gradePercent;
        }
    }

    /// <summary>Parametrii fizici ai trenului (accelerații în m/s²).</summary>
    public sealed class TrainConfig
    {
        public double MaxTractionAccel = 0.6;
        public double MaxBrakeDecel = 1.0;
        /// <summary>Frecare de rulare constantă.</summary>
        public double RollingResistance = 0.02;
        /// <summary>Rezistența aerului: decelerare = DragCoefficient * v².</summary>
        public double DragCoefficient = 0.0002;
        public double Gravity = 9.81;
    }

    /// <summary>Starea trenului pe linie.</summary>
    public sealed class TrainState
    {
        /// <summary>Viteza în m/s (niciodată negativă).</summary>
        public double Speed;
        /// <summary>Distanța parcursă pe linie, în metri.</summary>
        public double Distance;

        public double SpeedKmh => Speed * 3.6;
    }

    /// <summary>Fizica simplificată, deterministă, a trenului.</summary>
    public sealed class TrainSimulation
    {
        public TrainConfig Config { get; }
        public TrainState State { get; }

        public TrainSimulation(TrainConfig config = null, TrainState state = null)
        {
            Config = config ?? new TrainConfig();
            State = state ?? new TrainState();
        }

        public void Step(TrainInput input, double deltaTime)
        {
            if (deltaTime < 0) throw new ArgumentOutOfRangeException(nameof(deltaTime), "deltaTime nu poate fi negativ.");
            if (deltaTime == 0) return;

            double throttle = Clamp01(input.Throttle);
            double brake = Clamp01(input.Brake);
            double v0 = State.Speed;

            // Forțe care pot pune trenul în mișcare: tracțiune și componenta pantei (la vale ajută).
            double drive = throttle * Config.MaxTractionAccel - Config.Gravity * input.GradePercent / 100.0;
            // Forțe care doar se opun mișcării: frână, frecare, aer.
            double resist = brake * Config.MaxBrakeDecel + Config.RollingResistance + Config.DragCoefficient * v0 * v0;

            double v1 = v0 + drive * deltaTime;
            v1 = Math.Max(0, v1 - resist * deltaTime); // trenul nu merge înapoi

            State.Distance += (v0 + v1) * 0.5 * deltaTime;
            State.Speed = v1;
        }

        private static double Clamp01(double x) => x < 0 ? 0 : (x > 1 ? 1 : x);
    }
}
