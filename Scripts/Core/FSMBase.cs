using Godot;

namespace PalmOilSim.Core
{
    /// <summary>Common interface for all FSM states.</summary>
    public interface IState
    {
        void   Enter();
        void   Update(double delta);
        void   Exit();
        string GetStateName();
    }

    /// <summary>
    /// Generic Finite State Machine base. Extend this with TState : IState.
    /// Handles Enter/Update/Exit lifecycle automatically.
    /// </summary>
    public abstract partial class FSMBase<TState> : Node where TState : class, IState
    {
        public TState? CurrentState { get; private set; }

        public virtual void TransitionTo(TState newState)
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }

        public override void _Process(double delta)
        {
            CurrentState?.Update(delta);
        }

        public string GetCurrentStateName() => CurrentState?.GetStateName() ?? "None";

        public bool IsInState(string stateName) => CurrentState?.GetStateName() == stateName;
    }
}
