using Godot;
using PalmOilSim.Autoloads;

namespace PalmOilSim.Scenes
{
    /// <summary>
    /// Mock bootstrap manager for simulation loop initialization.
    /// Emits simulation tick through SignalBus.
    /// </summary>
    public partial class GameFlowManager : Node
    {
        [Export] public float SimulationSpeedHoursPerSecond { get; set; } = 1.0f;

        public override void _Ready()
        {
            GD.Print("[GameFlowManager] Mock loop initialized.");
        }

        public override void _Process(double delta)
        {
            if (SignalBus.Instance == null)
            {
                return;
            }

            float deltaHours = (float)delta * SimulationSpeedHoursPerSecond;
            SignalBus.Instance.EmitSimulationTick(deltaHours);
        }
    }
}
