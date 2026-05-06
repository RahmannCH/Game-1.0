using Godot;
using PalmOilSim.Core;
using PalmOilSim.Models;

namespace PalmOilSim.FSM
{
    /// <summary>
    /// Pre-Nursery State (0–3 months sim).
    /// Requires manual watering every 24 sim-hours.
    /// Transitions to MainNursery when WaterCount >= 72.
    /// </summary>
    public class PreNurseryState : IPlantState
    {
        private readonly PlantData _plant;
        private int   _waterCount    = 0;
        private double _lastWaterHour = -1.0;
        private const int   RequiredWaters    = 72;
        private const double WaterIntervalHrs = 24.0;

        public PreNurseryState(PlantData plant) => _plant = plant;

        public void Enter()
        {
            _plant.State = PlantStateName.PreNursery;
            EventBus.Dispatch_PlantStateChanged(_plant.Id, "PreNursery");
            GD.Print($"[Plant {_plant.Id}] → PreNursery");
        }

        public void Update(double delta)
        {
            // Decay: if not watered in time, lose growth progress
            if (_lastWaterHour >= 0 &&
                GameClock.Instance.HoursSince(_lastWaterHour) > WaterIntervalHrs + 12.0)
            {
                _plant.GrowthModifier = Mathf.Max(0.1f, _plant.GrowthModifier - 0.01f);
            }
        }

        public void Exit() { }

        public string GetStateName() => "PreNursery";
        public float  GetGrowthModifier() => _plant.GrowthModifier;
        public bool   CanHarvest() => false;
        public bool   IsVulnerableToPathogen() => false;

        /// <summary>Called by PlayerInput when player manually waters the seedling.</summary>
        public bool TryWater()
        {
            double now = GameClock.Instance.ElapsedHours;
            if (_lastWaterHour >= 0 && GameClock.Instance.HoursSince(_lastWaterHour) < WaterIntervalHrs)
                return false; // Too soon

            _waterCount++;
            _lastWaterHour = now;
            return true;
        }

        public bool IsReadyToTransition() => _waterCount >= RequiredWaters;
        public int  WaterCount            => _waterCount;
    }

    /// <summary>
    /// Main Nursery State (3–12 months sim).
    /// Requires NPK 15-15-6-4 application on schedule.
    /// Transitions to Vegetative when NutrientScore >= 0.75.
    /// </summary>
    public class MainNurseryState : IPlantState
    {
        private readonly PlantData _plant;
        private double _enterHour;
        private double _lastFertilizerHour = -1.0;
        private const double FertilizerIntervalHrs = 720.0; // 30 days

        public MainNurseryState(PlantData plant) => _plant = plant;

        public void Enter()
        {
            _enterHour = GameClock.Instance.ElapsedHours;
            _plant.State = PlantStateName.MainNursery;
            EventBus.Dispatch_PlantStateChanged(_plant.Id, "MainNursery");
        }

        public void Update(double delta)
        {
            // Natural nutrient decay
            _plant.NLevel  = Mathf.Max(0f, _plant.NLevel  - (float)(delta * 0.00002));
            _plant.KLevel  = Mathf.Max(0f, _plant.KLevel  - (float)(delta * 0.00001));

            if (_plant.NutrientScore < 0.5f)
                EventBus.Dispatch_NutrientDeficiency(_plant.Id, _plant.NutrientScore);

            _plant.AgeHours += delta;
        }

        public void Exit() { }

        public string GetStateName() => "MainNursery";
        public float  GetGrowthModifier() => Mathf.Clamp(_plant.NutrientScore / 0.75f, 0.1f, 1.2f);
        public bool   CanHarvest() => false;
        public bool   IsVulnerableToPathogen() => false;

        /// <summary>Apply NPK fertilizer. Dose in grams per plant.</summary>
        public void ApplyNPK(float doseGrams)
        {
            float monthsIn = (float)(GameClock.Instance.HoursSince(_enterHour) / 720.0);
            float targetDose = monthsIn <= 3 ? 50f : monthsIn <= 9 ? 100f : 150f;
            float ratio = doseGrams / targetDose;

            float boost = Mathf.Clamp(ratio, 0.1f, 1.2f) * 0.15f;
            _plant.NLevel  = Mathf.Min(1f, _plant.NLevel  + boost * 0.35f);
            _plant.PLevel  = Mathf.Min(1f, _plant.PLevel  + boost * 0.25f);
            _plant.KLevel  = Mathf.Min(1f, _plant.KLevel  + boost * 0.30f);
            _plant.MgLevel = Mathf.Min(1f, _plant.MgLevel + boost * 0.10f);
            _lastFertilizerHour = GameClock.Instance.ElapsedHours;
        }

        public bool IsReadyToTransition() => _plant.NutrientScore >= 0.75f;
    }
}
