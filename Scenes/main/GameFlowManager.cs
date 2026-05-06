using Godot;
using PalmOilSim.Core;

namespace PalmOilSim.Scenes.Main
{
    public enum GamePhase
    {
        Bootstrap = 0,
        SimulationRunning = 1,
        Paused = 2
    }

    /// <summary>
    /// Root flow orchestrator for Main scene.
    /// Decoupled from feature modules by listening to SignalBus events only.
    /// </summary>
    public partial class GameFlowManager : Node
    {
        public static GameFlowManager Instance { get; private set; } = null!;

        [Export] public bool AutoStartSimulation { get; set; } = true;

        public GamePhase CurrentPhase { get; private set; } = GamePhase.Bootstrap;
        public int TotalHarvestedBatches { get; private set; }
        public int TotalDegradedBatches { get; private set; }
        public float LastMarketPrice { get; private set; }

        public override void _Ready()
        {
            Instance = this;
            SignalBus.OnTBSHarvested += HandleTbsHarvested;
            SignalBus.OnTBSDegraded += HandleTbsDegraded;
            SignalBus.OnCPOPriceUpdated += HandleMarketPriceUpdated;

            SetPhase(AutoStartSimulation ? GamePhase.SimulationRunning : GamePhase.Bootstrap);
            GD.Print("[Main.GameFlowManager] Initialized with decoupled SignalBus subscriptions.");
        }

        public override void _ExitTree()
        {
            SignalBus.OnTBSHarvested -= HandleTbsHarvested;
            SignalBus.OnTBSDegraded -= HandleTbsDegraded;
            SignalBus.OnCPOPriceUpdated -= HandleMarketPriceUpdated;
        }

        public void PauseSimulation() => SetPhase(GamePhase.Paused);
        public void ResumeSimulation() => SetPhase(GamePhase.SimulationRunning);

        private void SetPhase(GamePhase nextPhase)
        {
            int previous = (int)CurrentPhase;
            CurrentPhase = nextPhase;
            SignalBus.Dispatch_PhaseChanged(previous, (int)nextPhase);
        }

        private void HandleTbsHarvested(int batchId, float weightKg, double harvestedAtHour) => TotalHarvestedBatches++;
        private void HandleTbsDegraded(int batchId) => TotalDegradedBatches++;
        private void HandleMarketPriceUpdated(float cpoPrice, float indeksK) => LastMarketPrice = cpoPrice;
    }
}
