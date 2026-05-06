using Godot;
using PalmOilSim.Core;
using PalmOilSim.Models;

namespace PalmOilSim.FSM
{
    /// <summary>
    /// Pathogen Infected State.
    /// Ganoderma applies DOT. Visual: necrotic yellow → dead skirt leaves.
    /// Transitions to Deceased when NutrientScore reaches 0.
    /// </summary>
    public class PathogenInfectedState : IPlantState
    {
        private readonly PlantData _plant;
        private double _lastDotHour = -1.0;
        private const double DotIntervalHrs = 24.0;
        private const float  NutrientDotRate = 0.02f;
        private const float  GrowthDecayRate = 0.03f;

        public PathogenInfectedState(PlantData plant) => _plant = plant;

        public void Enter()
        {
            _plant.State = PlantStateName.PathogenInfected;
            EventBus.Dispatch_PlantStateChanged(_plant.Id, "PathogenInfected");
            EventBus.Dispatch_GanodermaInfected(_plant.Id, _plant.InfectionLevel);
            _lastDotHour = GameClock.Instance.ElapsedHours;
        }

        public void Update(double delta)
        {
            _plant.AgeHours += delta;

            // Apply DOT every 24 sim-hours
            if (GameClock.Instance.HasElapsed(_lastDotHour, DotIntervalHrs))
            {
                float dot = NutrientDotRate * _plant.InfectionLevel;
                _plant.NLevel  = Mathf.Max(0f, _plant.NLevel  - dot);
                _plant.PLevel  = Mathf.Max(0f, _plant.PLevel  - dot * 0.8f);
                _plant.KLevel  = Mathf.Max(0f, _plant.KLevel  - dot * 0.9f);
                _plant.MgLevel = Mathf.Max(0f, _plant.MgLevel - dot * 0.5f);
                _plant.GrowthModifier = Mathf.Max(0.05f, _plant.GrowthModifier - GrowthDecayRate);
                _lastDotHour = GameClock.Instance.ElapsedHours;

                EventBus.Dispatch_GanodermaInfected(_plant.Id, _plant.InfectionLevel);
            }
        }

        public void Exit() { }

        public string GetStateName() => "PathogenInfected";
        public float  GetGrowthModifier() => _plant.GrowthModifier;
        public bool   CanHarvest() => _plant.FruitReady && _plant.InfectionLevel < 0.7f;
        public bool   IsVulnerableToPathogen() => true;

        public bool IsReadyToDie() => _plant.NutrientScore <= 0.05f;

        /// <summary>Apply fungicide: reduces InfectionLevel by 0.3.</summary>
        public void ApplyFungicide()
        {
            _plant.InfectionLevel = Mathf.Max(0f, _plant.InfectionLevel - 0.3f);
            if (_plant.InfectionLevel <= 0f)
                EventBus.Dispatch_PlantStateChanged(_plant.Id, "Recovered→Productive");
        }
    }

    /// <summary>
    /// Deceased State — terminal. No harvesting, no recovery.
    /// Grid slot can be cleared and replanted.
    /// </summary>
    public class DeceasedState : IPlantState
    {
        private readonly PlantData _plant;

        public DeceasedState(PlantData plant) => _plant = plant;

        public void Enter()
        {
            _plant.State       = PlantStateName.Deceased;
            _plant.FruitReady  = false;
            EventBus.Dispatch_PlantStateChanged(_plant.Id, "Deceased");
            EventBus.Dispatch_PlantDeceased(_plant.Id);
        }

        public void Update(double delta) { }
        public void Exit() { }

        public string GetStateName() => "Deceased";
        public float  GetGrowthModifier() => 0f;
        public bool   CanHarvest() => false;
        public bool   IsVulnerableToPathogen() => false;
    }
}
