using Godot;
using PalmOilSim.Core;
using PalmOilSim.Models;
using System.Collections.Generic;

namespace PalmOilSim.Scenes.Entities.PalmTree.Fsm
{
    /// <summary>
    /// Productive phase with strict 48-hour post-harvest degradation tracking.
    /// </summary>
    public class ProductiveState : IPlantState
    {
        private readonly PlantData _plant;
        private readonly PlantVarietyConfig _variety;
        private readonly Dictionary<int, double> _activeHarvestDeadlines = new();
        private bool _subscribedToTick;

        private double _lastFruitSetHour = -1.0;
        private const double FruitingCycleHours = 240.0;
        private const double TbsDegradationHours = 48.0;

        public ProductiveState(PlantData plant, PlantVarietyConfig variety)
        {
            _plant = plant;
            _variety = variety;
        }

        public void Enter()
        {
            _plant.State = PlantStateName.Productive;
            SignalBus.Dispatch_PlantStateChanged(_plant.Id, "Productive");
            StartFruitCycle();
            SubscribeSimulationTick();
        }

        public void Update(double delta)
        {
            _plant.AgeHours += delta;

            if (_lastFruitSetHour >= 0 && GameClock.Instance.HasElapsed(_lastFruitSetHour, FruitingCycleHours))
            {
                _plant.FruitReady = true;
                _plant.FruitSetHour = _lastFruitSetHour;
                _lastFruitSetHour = -1.0;
            }

            _plant.NLevel = Mathf.Max(0f, _plant.NLevel - (float)(delta * 0.000020));
            _plant.KLevel = Mathf.Max(0f, _plant.KLevel - (float)(delta * 0.000015));
        }

        public void PerformAndTransition(double delta)
        {
            Update(delta);
            EvaluateDegradation();
        }

        public void Exit()
        {
            UnsubscribeSimulationTick();
            _activeHarvestDeadlines.Clear();
        }

        public string GetStateName() => "Productive";
        public float GetGrowthModifier() => Mathf.Clamp(_plant.NutrientScore, 0.3f, 1.5f);
        public bool CanHarvest() => _plant.FruitReady;
        public bool IsVulnerableToPathogen() => true;

        public void RegisterHarvest(int batchId, float weightKg)
        {
            double harvestedAtHour = GameClock.Instance.ElapsedHours;
            _activeHarvestDeadlines[batchId] = harvestedAtHour;
            _plant.FruitReady = false;
            _plant.LastHarvestHour = harvestedAtHour;
            SignalBus.Dispatch_TBSHarvested(batchId, weightKg, harvestedAtHour);
            StartFruitCycle();
        }

        public void MarkBatchDelivered(int batchId, string routeType)
        {
            _activeHarvestDeadlines.Remove(batchId);
            SignalBus.Dispatch_TBSDelivered(batchId, routeType);
        }

        public float GetYieldKg() => _variety.MaxTbsYieldKg * GetGrowthModifier() * (1f - _plant.InfectionLevel * 0.4f);

        private void StartFruitCycle() => _lastFruitSetHour = GameClock.Instance.ElapsedHours;

        private void SubscribeSimulationTick()
        {
            if (_subscribedToTick)
                return;

            SignalBus.OnSimulationTick += HandleSimulationTick;
            _subscribedToTick = true;
        }

        private void UnsubscribeSimulationTick()
        {
            if (!_subscribedToTick)
                return;

            SignalBus.OnSimulationTick -= HandleSimulationTick;
            _subscribedToTick = false;
        }

        private void HandleSimulationTick(double deltaSeconds, double simulationHour) => EvaluateDegradation();

        private void EvaluateDegradation()
        {
            if (_activeHarvestDeadlines.Count == 0)
                return;

            List<int> degradedBatchIds = new();
            foreach (KeyValuePair<int, double> entry in _activeHarvestDeadlines)
            {
                if (GameClock.Instance.HasElapsed(entry.Value, TbsDegradationHours))
                    degradedBatchIds.Add(entry.Key);
            }

            foreach (int batchId in degradedBatchIds)
            {
                _activeHarvestDeadlines.Remove(batchId);
                SignalBus.Dispatch_TBSDegraded(batchId);
            }
        }
    }
}
