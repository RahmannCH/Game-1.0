using PalmOilSim.Core;

namespace PalmOilSim.Scenes.Entities.PalmTree.Fsm
{
    /// <summary>
    /// FSM contract for palm tree lifecycle states.
    /// </summary>
    public interface IPlantState : IState
    {
        void PerformAndTransition(double delta) => Update(delta);
        float GetGrowthModifier();
        bool CanHarvest();
        bool IsVulnerableToPathogen();
    }
}
