using Godot;
using System;

namespace PalmOilSim.Core
{
    /// <summary>
    /// Godot Autoload singleton as central decoupled message hub.
    /// All cross-module communication should go through this bus.
    /// </summary>
    public partial class SignalBus : Node
    {
        public static SignalBus Instance { get; private set; } = null!;
        [Export] public bool EmitSimulationTick { get; set; } = true;

        // Global simulation
        public static event Action<double, double>? OnSimulationTick;

        // Plant Lifecycle
        public static event Action<int, string>? OnPlantStateChanged;
        public static event Action<int, float>? OnGanodermaInfected;
        public static event Action<int>? OnPlantDeceased;
        public static event Action<int, float>? OnNutrientDeficiency;

        // Harvest & TBS
        public static event Action<int, float, double>? OnFruitHarvested;
        public static event Action<int, float, double>? OnTBSHarvested;
        public static event Action<int>? OnFruitDegraded;
        public static event Action<int>? OnTBSDegraded;
        public static event Action<int, string>? OnTBSDelivered;
        public static event Action<int, int>? OnTBSFraksiAssigned;

        // Logistics
        public static event Action<int, string, float>? OnLogisticsRouteSelected;
        public static event Action<int, float>? OnWeatherDelayApplied;
        public static event Action<float, float>? OnPlasmaViolation;
        public static event Action? OnBauginganTriggered;

        // Economics
        public static event Action<float, float>? OnCPOPriceUpdated;
        public static event Action<int, float, float, bool>? OnSaleCompleted;
        public static event Action<int, float>? OnTadlisApplied;

        // Automation
        public static event Action<int, int, float>? OnScriptExecuted;
        public static event Action<int>? OnRAMExhausted;
        public static event Action<string>? OnTerminalOutput;
        public static event Action<int, int>? OnDroneDeployed;

        // Weather & Game Flow
        public static event Action<string>? OnWeatherChanged;
        public static event Action<int, int>? OnPhaseChanged;

        public override void _Ready()
        {
            Instance = this;
        }

        public override void _Process(double delta)
        {
            if (!EmitSimulationTick)
                return;

            double simHour = GameClock.Instance != null ? GameClock.Instance.ElapsedHours : 0.0;
            Dispatch_SimulationTick(delta, simHour);
        }

        // Dispatchers
        public static void Dispatch_SimulationTick(double deltaSeconds, double simulationHour) => OnSimulationTick?.Invoke(deltaSeconds, simulationHour);
        public static void Dispatch_PlantStateChanged(int id, string stateName) => OnPlantStateChanged?.Invoke(id, stateName);
        public static void Dispatch_GanodermaInfected(int id, float level) => OnGanodermaInfected?.Invoke(id, level);
        public static void Dispatch_PlantDeceased(int id) => OnPlantDeceased?.Invoke(id);
        public static void Dispatch_NutrientDeficiency(int id, float score) => OnNutrientDeficiency?.Invoke(id, score);

        public static void Dispatch_FruitHarvested(int batchId, float weightKg, double harvestedAtHour) => OnFruitHarvested?.Invoke(batchId, weightKg, harvestedAtHour);
        public static void Dispatch_TBSHarvested(int batchId, float weightKg, double harvestedAtHour)
        {
            OnFruitHarvested?.Invoke(batchId, weightKg, harvestedAtHour);
            OnTBSHarvested?.Invoke(batchId, weightKg, harvestedAtHour);
        }
        public static void Dispatch_FruitDegraded(int batchId) => OnFruitDegraded?.Invoke(batchId);
        public static void Dispatch_TBSDegraded(int batchId)
        {
            OnFruitDegraded?.Invoke(batchId);
            OnTBSDegraded?.Invoke(batchId);
        }
        public static void Dispatch_TBSDelivered(int batchId, string route) => OnTBSDelivered?.Invoke(batchId, route);
        public static void Dispatch_TBSFraksiAssigned(int batchId, int fraksiGrade) => OnTBSFraksiAssigned?.Invoke(batchId, fraksiGrade);

        public static void Dispatch_LogisticsRoute(int batchId, string routeType, float etaHours) => OnLogisticsRouteSelected?.Invoke(batchId, routeType, etaHours);
        public static void Dispatch_WeatherDelay(int routeId, float delayedHours) => OnWeatherDelayApplied?.Invoke(routeId, delayedHours);
        public static void Dispatch_PlasmaViolation(float totalHa, float plasmaRatio) => OnPlasmaViolation?.Invoke(totalHa, plasmaRatio);
        public static void Dispatch_BauginganTriggered() => OnBauginganTriggered?.Invoke();

        public static void Dispatch_CPOPriceUpdated(float cpoPrice, float indeksK) => OnCPOPriceUpdated?.Invoke(cpoPrice, indeksK);
        public static void Dispatch_SaleCompleted(int batchId, float grossRevenue, float netRevenue, bool middlemanUsed) => OnSaleCompleted?.Invoke(batchId, grossRevenue, netRevenue, middlemanUsed);
        public static void Dispatch_TadlisApplied(int batchId, float deductedAmount) => OnTadlisApplied?.Invoke(batchId, deductedAmount);

        public static void Dispatch_ScriptExecuted(int scriptId, int threadCount, float ramUsed) => OnScriptExecuted?.Invoke(scriptId, threadCount, ramUsed);
        public static void Dispatch_RAMExhausted(int scriptId) => OnRAMExhausted?.Invoke(scriptId);
        public static void Dispatch_TerminalOutput(string message) => OnTerminalOutput?.Invoke(message);
        public static void Dispatch_DroneDeployed(int droneId, int plotId) => OnDroneDeployed?.Invoke(droneId, plotId);

        public static void Dispatch_WeatherChanged(string weatherType) => OnWeatherChanged?.Invoke(weatherType);
        public static void Dispatch_PhaseChanged(int previousPhase, int nextPhase) => OnPhaseChanged?.Invoke(previousPhase, nextPhase);
    }
}
