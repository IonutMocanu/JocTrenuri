using System;

namespace Tren.Core.Train
{
    /// <summary>Parametri reglabili pentru motor (valori implicite pentru o locomotivă diesel simplificată).</summary>
    public sealed class EngineConfig
    {
        /// <summary>Capacitatea rezervorului, în litri.</summary>
        public float FuelCapacityLiters = 1000f;
        /// <summary>Consum la maneta 1.0, în litri/secundă. Consumul e proporțional cu maneta.</summary>
        public float FuelPerSecondAtFullThrottle = 0.5f;

        /// <summary>Temperatura ambiantă (°C); motorul nu se răcește sub ea.</summary>
        public float AmbientTemperatureC = 20f;
        /// <summary>Peste acest nivel al manetei (turație mare), motorul se încălzește.</summary>
        public float HighRevThrottle = 0.7f;
        /// <summary>Încălzire (°C/s) la maneta 1.0; scade liniar spre 0 la pragul de turație mare.</summary>
        public float HeatingPerSecondAtFullThrottle = 2f;
        /// <summary>Răcire (°C/s) când maneta e sub pragul de turație mare sau motorul e oprit.</summary>
        public float CoolingPerSecond = 1f;
        /// <summary>De la această temperatură motorul e supraîncălzit.</summary>
        public float OverheatTemperatureC = 110f;
        /// <summary>Supraîncălzirea dispare doar când temperatura coboară la această valoare (histerezis).</summary>
        public float RecoveredTemperatureC = 90f;
        /// <summary>Factorul de putere când motorul e supraîncălzit.</summary>
        public float OverheatPowerFactor = 0.5f;
    }

    /// <summary>
    /// Combustibil și temperatura motorului. Logică deterministă, fără UnityEngine.
    /// Rezultatul principal e <see cref="PowerFactor"/>, cu care se înmulțește tracțiunea.
    /// </summary>
    public sealed class Engine
    {
        public EngineConfig Config { get; }
        public float FuelLiters { get; private set; }
        public float TemperatureC { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsOverheated { get; private set; }

        /// <summary>0 dacă motorul e oprit, <see cref="EngineConfig.OverheatPowerFactor"/> dacă e supraîncălzit, altfel 1.</summary>
        public float PowerFactor
        {
            get
            {
                if (!IsRunning) return 0f;
                return IsOverheated ? Config.OverheatPowerFactor : 1f;
            }
        }

        public Engine(EngineConfig config = null, float? initialFuelLiters = null)
        {
            Config = config ?? new EngineConfig();
            FuelLiters = Clamp(initialFuelLiters ?? Config.FuelCapacityLiters, 0f, Config.FuelCapacityLiters);
            TemperatureC = Config.AmbientTemperatureC;
            IsRunning = FuelLiters > 0f;
        }

        /// <param name="throttle">Maneta, 0–1 (valorile din afară sunt limitate).</param>
        /// <param name="deltaTime">Secunde; valorile negative sunt ignorate.</param>
        public void Update(float throttle, float deltaTime)
        {
            if (deltaTime <= 0f) return;
            throttle = IsRunning ? Clamp(throttle, 0f, 1f) : 0f;

            if (IsRunning)
            {
                FuelLiters -= Config.FuelPerSecondAtFullThrottle * throttle * deltaTime;
                if (FuelLiters <= 0f)
                {
                    FuelLiters = 0f;
                    IsRunning = false;
                }
            }

            UpdateTemperature(throttle, deltaTime);
        }

        private void UpdateTemperature(float throttle, float deltaTime)
        {
            if (throttle > Config.HighRevThrottle)
            {
                float range = 1f - Config.HighRevThrottle;
                float intensity = range > 0f ? (throttle - Config.HighRevThrottle) / range : 1f;
                TemperatureC += Config.HeatingPerSecondAtFullThrottle * intensity * deltaTime;
            }
            else
            {
                TemperatureC = Math.Max(Config.AmbientTemperatureC, TemperatureC - Config.CoolingPerSecond * deltaTime);
            }

            if (TemperatureC >= Config.OverheatTemperatureC) IsOverheated = true;
            else if (TemperatureC <= Config.RecoveredTemperatureC) IsOverheated = false;
        }

        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
    }
}
