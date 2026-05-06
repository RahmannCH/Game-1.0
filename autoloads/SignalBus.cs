using Godot;
using System;

namespace PalmOilSim.Autoloads
{
    /// <summary>
    /// Global event hub for decoupled cross-module communication.
    /// Register this script as Godot Autoload singleton.
    /// </summary>
    public partial class SignalBus : Node
    {
        public static SignalBus Instance { get; private set; } = null!;

        public event Action<float>? OnSimulationTick;
        public event Action<int>? OnFruitHarvested;
        public event Action<int>? OnFruitDegraded;
        public event Action<float>? OnMarketPriceChanged;

        public override void _Ready()
        {
            Instance = this;
        }

        public void EmitSimulationTick(float deltaHours)
        {
            OnSimulationTick?.Invoke(deltaHours);
        }

        public void EmitFruitHarvested(int batchId)
        {
            OnFruitHarvested?.Invoke(batchId);
        }

        public void EmitFruitDegraded(int batchId)
        {
            OnFruitDegraded?.Invoke(batchId);
        }

        public void EmitMarketPriceChanged(float cpoPrice)
        {
            OnMarketPriceChanged?.Invoke(cpoPrice);
        }
    }
}
