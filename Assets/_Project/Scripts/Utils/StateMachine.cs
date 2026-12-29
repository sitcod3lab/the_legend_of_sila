using System;
using System.Collections.Generic;

namespace Kage.Core
{
    /// <summary>
    /// Generic finite state machine with enter/exit/tick lifecycle.
    /// States register with the machine; transitions are handled by the owner.
    /// ADR-001: Generic StateMachine&lt;T&gt; pattern.
    /// </summary>
    public interface IState<T>
    {
        void Enter(T owner);
        void Exit(T owner);
        void Tick(T owner, float deltaTime);
    }

    public sealed class StateMachine<T> where T : class
    {
        private readonly Dictionary<Type, IState<T>> _states = new();
        private readonly T _owner;

        public IState<T> CurrentState { get; private set; }
        public Type CurrentStateType => CurrentState?.GetType();

        public StateMachine(T owner)
        {
            _owner = owner;
        }

        public void AddState<TState>(TState state) where TState : IState<T>
        {
            _states[typeof(TState)] = state;
        }

        public void TransitionTo<TState>() where TState : IState<T>
        {
            var type = typeof(TState);
            if (!_states.TryGetValue(type, out var nextState))
                throw new InvalidOperationException($"State {type.Name} not registered.");

            if (CurrentStateType == type) return;

            CurrentState?.Exit(_owner);
            CurrentState = nextState;
            CurrentState.Enter(_owner);
        }

        public void Tick(float deltaTime)
        {
            CurrentState?.Tick(_owner, deltaTime);
        }

        public bool IsInState<TState>() where TState : IState<T>
        {
            return CurrentStateType == typeof(TState);
        }
    }
}
