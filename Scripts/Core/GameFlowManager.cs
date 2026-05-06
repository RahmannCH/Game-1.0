using Godot;

namespace PalmOilSim.Core
{
    public enum GamePhase { Bootstrap = 0, SimulationRunning = 1, Paused = 2 }

    /// <summary>
    /// Root orchestrator attached to Main scene.
    /// Handles high-level flow while staying decoupled through SignalBus.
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

            if (AutoStartSimulation)
                SetPhase(GamePhase.SimulationRunning);
            else
                SetPhase(GamePhase.Bootstrap);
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
            GD.Print($"[GameFlow] Phase {previous} -> {(int)nextPhase}");
        }

        private void HandleTbsHarvested(int batchId, float weightKg, double harvestedAtHour) => TotalHarvestedBatches++;
        private void HandleTbsDegraded(int batchId) => TotalDegradedBatches++;
        private void HandleMarketPriceUpdated(float cpoPrice, float indeksK) => LastMarketPrice = cpoPrice;
    }
}
