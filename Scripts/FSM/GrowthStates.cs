using Godot;
using PalmOilSim.Core;
using PalmOilSim.Models;

namespace PalmOilSim.FSM
{
    /// <summary>
    /// Vegetative State (1–3 years sim).
    /// Tree grows, nutrient management continues.
    /// Transitions to Productive after vegetative_duration_days.
    /// </summary>
    public class VegetativeState : IPlantState
    {
        private readonly PlantData            _plant;
        private readonly PlantVarietyConfig   _variety;

        public VegetativeState(PlantData plant, PlantVarietyConfig variety)
        {
            _plant   = plant;
            _variety = variety;
        }

        public void Enter()
        {
            _plant.State = PlantStateName.Vegetative;
            EventBus.Dispatch_PlantStateChanged(_plant.Id, "Vegetative");
        }

        public void Update(double delta)
        {
            _plant.AgeHours += delta;
            // Slow natural nutrient decay during vegetative
            _plant.NLevel = Mathf.Max(0f, _plant.NLevel - (float)(delta * 0.000015));
            _plant.KLevel = Mathf.Max(0f, _plant.KLevel - (float)(delta * 0.000010));
        }

        public void Exit() { }

        public string GetStateName() => "Vegetative";
        public float  GetGrowthModifier() => Mathf.Clamp(_plant.NutrientScore, 0.2f, 1.0f);
        public bool   CanHarvest() => false;
        public bool   IsVulnerableToPathogen() => true;

        public bool IsReadyToTransition()
        {
            double targetHours = _variety.VegetativeDurationDays * 24.0;
            return _plant.AgeHours >= targetHours;
        }
    }

}
