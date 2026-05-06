namespace PalmOilSim.FSM
{
    /// <summary>
    /// Foundational contract for palm tree FSM states.
    /// Includes deterministic transition step for decoupled simulation loops.
    /// </summary>
    public interface IPlantState : Core.IState
    {
        /// <summary>
        /// Execute state behavior and evaluate transitions in one deterministic step.
        /// Default implementation keeps compatibility with existing Update-based states.
        /// </summary>
        void PerformAndTransition(double delta) => Update(delta);

        /// <summary>Multiplier applied to growth calculations. Range 0.0–1.5.</summary>
        float GetGrowthModifier();

        /// <summary>True only in Productive state with FruitReady == true.</summary>
        bool CanHarvest();

        /// <summary>True if Ganoderma infection can be applied to this state.</summary>
        bool IsVulnerableToPathogen();
    }
}
