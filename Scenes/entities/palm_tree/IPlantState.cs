namespace PalmOilSim.Scenes.Entities.PalmTree
{
    /// <summary>
    /// Interface contract for palm tree finite state machine.
    /// </summary>
    public interface IPlantState
    {
        string StateName { get; }
        void Enter(PalmTree tree);
        void Update(PalmTree tree, float deltaHours);
        void Exit(PalmTree tree);
    }
}
