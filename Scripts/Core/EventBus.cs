using System;

namespace PalmOilSim.Core
{
    [Obsolete("Use SignalBus as the central event hub.", false)]
    public static class EventBus
    {
        public static event Action<double, double>? OnSimulationTick
        {
            add => SignalBus.OnSimulationTick += value;
            remove => SignalBus.OnSimulationTick -= value;
        }

        // Plant Lifecycle
        public static event Action<int, string>? OnPlantStateChanged
        {
            add => SignalBus.OnPlantStateChanged += value;
            remove => SignalBus.OnPlantStateChanged -= value;
        }
        public static event Action<int, float>? OnGanodermaInfected
        {
            add => SignalBus.OnGanodermaInfected += value;
            remove => SignalBus.OnGanodermaInfected -= value;
        }
        public static event Action<int>? OnPlantDeceased
        {
            add => SignalBus.OnPlantDeceased += value;
            remove => SignalBus.OnPlantDeceased -= value;
        }
        public static event Action<int, float>? OnNutrientDeficiency
        {
            add => SignalBus.OnNutrientDeficiency += value;
            remove => SignalBus.OnNutrientDeficiency -= value;
        }

        // Harvest & TBS
        public static event Action<int, float, double>? OnFruitHarvested
        {
            add => SignalBus.OnFruitHarvested += value;
            remove => SignalBus.OnFruitHarvested -= value;
        }
        public static event Action<int, float, double>? OnTBSHarvested
        {
            add => SignalBus.OnTBSHarvested += value;
            remove => SignalBus.OnTBSHarvested -= value;
        }
        public static event Action<int>? OnFruitDegraded
        {
            add => SignalBus.OnFruitDegraded += value;
            remove => SignalBus.OnFruitDegraded -= value;
        }
        public static event Action<int>? OnTBSDegraded
        {
            add => SignalBus.OnTBSDegraded += value;
            remove => SignalBus.OnTBSDegraded -= value;
        }
        public static event Action<int, string>? OnTBSDelivered
        {
            add => SignalBus.OnTBSDelivered += value;
            remove => SignalBus.OnTBSDelivered -= value;
        }
        public static event Action<int, int>? OnTBSFraksiAssigned
        {
            add => SignalBus.OnTBSFraksiAssigned += value;
            remove => SignalBus.OnTBSFraksiAssigned -= value;
        }

        // Logistics
        public static event Action<int, string, float>? OnLogisticsRouteSelected
        {
            add => SignalBus.OnLogisticsRouteSelected += value;
            remove => SignalBus.OnLogisticsRouteSelected -= value;
        }
        public static event Action<int, float>? OnWeatherDelayApplied
        {
            add => SignalBus.OnWeatherDelayApplied += value;
            remove => SignalBus.OnWeatherDelayApplied -= value;
        }
        public static event Action<float, float>? OnPlasmaViolation
        {
            add => SignalBus.OnPlasmaViolation += value;
            remove => SignalBus.OnPlasmaViolation -= value;
        }
        public static event Action? OnBauginganTriggered
        {
            add => SignalBus.OnBauginganTriggered += value;
            remove => SignalBus.OnBauginganTriggered -= value;
        }

        // Economics
        public static event Action<float, float>? OnCPOPriceUpdated
        {
            add => SignalBus.OnCPOPriceUpdated += value;
            remove => SignalBus.OnCPOPriceUpdated -= value;
        }
        public static event Action<int, float, float, bool>? OnSaleCompleted
        {
            add => SignalBus.OnSaleCompleted += value;
            remove => SignalBus.OnSaleCompleted -= value;
        }
        public static event Action<int, float>? OnTadlisApplied
        {
            add => SignalBus.OnTadlisApplied += value;
            remove => SignalBus.OnTadlisApplied -= value;
        }

        // Automation
        public static event Action<int, int, float>? OnScriptExecuted
        {
            add => SignalBus.OnScriptExecuted += value;
            remove => SignalBus.OnScriptExecuted -= value;
        }
        public static event Action<int>? OnRAMExhausted
        {
            add => SignalBus.OnRAMExhausted += value;
            remove => SignalBus.OnRAMExhausted -= value;
        }
        public static event Action<string>? OnTerminalOutput
        {
            add => SignalBus.OnTerminalOutput += value;
            remove => SignalBus.OnTerminalOutput -= value;
        }
        public static event Action<int, int>? OnDroneDeployed
        {
            add => SignalBus.OnDroneDeployed += value;
            remove => SignalBus.OnDroneDeployed -= value;
        }

        // Weather & Game Flow
        public static event Action<string>? OnWeatherChanged
        {
            add => SignalBus.OnWeatherChanged += value;
            remove => SignalBus.OnWeatherChanged -= value;
        }
        public static event Action<int, int>? OnPhaseChanged
        {
            add => SignalBus.OnPhaseChanged += value;
            remove => SignalBus.OnPhaseChanged -= value;
        }

        // Dispatchers
        public static void Dispatch_SimulationTick(double deltaSeconds, double simulationHour) => SignalBus.Dispatch_SimulationTick(deltaSeconds, simulationHour);
        public static void Dispatch_PlantStateChanged(int id, string stateName) => SignalBus.Dispatch_PlantStateChanged(id, stateName);
        public static void Dispatch_GanodermaInfected(int id, float level) => SignalBus.Dispatch_GanodermaInfected(id, level);
        public static void Dispatch_PlantDeceased(int id) => SignalBus.Dispatch_PlantDeceased(id);
        public static void Dispatch_NutrientDeficiency(int id, float score) => SignalBus.Dispatch_NutrientDeficiency(id, score);
        public static void Dispatch_FruitHarvested(int batchId, float weightKg, double harvestedAtHour) => SignalBus.Dispatch_FruitHarvested(batchId, weightKg, harvestedAtHour);
        public static void Dispatch_TBSHarvested(int batchId, float weightKg, double harvestedAtHour) => SignalBus.Dispatch_TBSHarvested(batchId, weightKg, harvestedAtHour);
        public static void Dispatch_FruitDegraded(int batchId) => SignalBus.Dispatch_FruitDegraded(batchId);
        public static void Dispatch_TBSDegraded(int batchId) => SignalBus.Dispatch_TBSDegraded(batchId);
        public static void Dispatch_TBSDelivered(int batchId, string routeType) => SignalBus.Dispatch_TBSDelivered(batchId, routeType);
        public static void Dispatch_TBSFraksiAssigned(int batchId, int fraksiGrade) => SignalBus.Dispatch_TBSFraksiAssigned(batchId, fraksiGrade);
        public static void Dispatch_LogisticsRoute(int batchId, string routeType, float etaHours) => SignalBus.Dispatch_LogisticsRoute(batchId, routeType, etaHours);
        public static void Dispatch_WeatherDelay(int routeId, float delayedHours) => SignalBus.Dispatch_WeatherDelay(routeId, delayedHours);
        public static void Dispatch_PlasmaViolation(float totalHa, float plasmaRatio) => SignalBus.Dispatch_PlasmaViolation(totalHa, plasmaRatio);
        public static void Dispatch_BauginganTriggered() => SignalBus.Dispatch_BauginganTriggered();
        public static void Dispatch_CPOPriceUpdated(float cpoPrice, float indeksK) => SignalBus.Dispatch_CPOPriceUpdated(cpoPrice, indeksK);
        public static void Dispatch_SaleCompleted(int batchId, float grossRevenue, float netRevenue, bool middlemanUsed) => SignalBus.Dispatch_SaleCompleted(batchId, grossRevenue, netRevenue, middlemanUsed);
        public static void Dispatch_TadlisApplied(int batchId, float deductedAmount) => SignalBus.Dispatch_TadlisApplied(batchId, deductedAmount);
        public static void Dispatch_ScriptExecuted(int scriptId, int threadCount, float ramUsed) => SignalBus.Dispatch_ScriptExecuted(scriptId, threadCount, ramUsed);
        public static void Dispatch_RAMExhausted(int scriptId) => SignalBus.Dispatch_RAMExhausted(scriptId);
        public static void Dispatch_TerminalOutput(string message) => SignalBus.Dispatch_TerminalOutput(message);
        public static void Dispatch_DroneDeployed(int droneId, int plotId) => SignalBus.Dispatch_DroneDeployed(droneId, plotId);
        public static void Dispatch_WeatherChanged(string weatherType) => SignalBus.Dispatch_WeatherChanged(weatherType);
        public static void Dispatch_PhaseChanged(int previousPhase, int nextPhase) => SignalBus.Dispatch_PhaseChanged(previousPhase, nextPhase);
    }
}
