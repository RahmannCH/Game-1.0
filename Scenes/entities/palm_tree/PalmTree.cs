using Godot;
using PalmOilSim.Autoloads;
using System.Collections.Generic;

namespace PalmOilSim.Scenes.Entities.PalmTree
{
    public partial class PalmTree : Node2D
    {
        [Export] public int TreeId { get; set; }
        [Export] public float AgeHours { get; private set; }

        private IPlantState? _currentState;
        private readonly Dictionary<int, float> _harvestDeadlines = new();

        public override void _Ready()
        {
            if (SignalBus.Instance != null)
            {
                SignalBus.Instance.OnSimulationTick += HandleSimulationTick;
            }
        }

        public override void _ExitTree()
        {
            if (SignalBus.Instance != null)
            {
                SignalBus.Instance.OnSimulationTick -= HandleSimulationTick;
            }
        }

        public void TransitionTo(IPlantState nextState)
        {
            _currentState?.Exit(this);
            _currentState = nextState;
            _currentState.Enter(this);
        }

        public void RegisterHarvest(int batchId)
        {
            _harvestDeadlines[batchId] = AgeHours + 48.0f;
            SignalBus.Instance?.EmitFruitHarvested(batchId);
        }

        public void MarkBatchDelivered(int batchId)
        {
            _harvestDeadlines.Remove(batchId);
        }

        private void HandleSimulationTick(float deltaHours)
        {
            AgeHours += deltaHours;
            _currentState?.Update(this, deltaHours);
            EvaluateBatchDegradation();
        }

        private void EvaluateBatchDegradation()
        {
            if (_harvestDeadlines.Count == 0)
            {
                return;
            }

            List<int> degradedBatches = new();
            foreach ((int batchId, float deadlineHour) in _harvestDeadlines)
            {
                if (AgeHours >= deadlineHour)
                {
                    degradedBatches.Add(batchId);
                }
            }

            foreach (int batchId in degradedBatches)
            {
                _harvestDeadlines.Remove(batchId);
                SignalBus.Instance?.EmitFruitDegraded(batchId);
            }
        }
    }
}
