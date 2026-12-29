using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kage.Core
{
    /// <summary>
    /// ScriptableObject event channel for decoupled communication.
    /// Raisers call Raise(); listeners Subscribe()/Unsubscribe().
    /// Create asset via: Assets → Create → Kage → Event Channel
    /// </summary>
    [CreateAssetMenu(fileName = "NewEventChannel", menuName = "Kage/Event Channel")]
    public sealed class EventChannel : ScriptableObject
    {
        private readonly HashSet<Action> _listeners = new();

        public void Raise()
        {
            foreach (var listener in _listeners)
                listener?.Invoke();
        }

        public void Subscribe(Action listener) => _listeners.Add(listener);
        public void Unsubscribe(Action listener) => _listeners.Remove(listener);

        public void Clear() => _listeners.Clear();

        private void OnDisable() => Clear();
    }

    /// <summary>
    /// Generic event channel with payload.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEventChannel_T", menuName = "Kage/Event Channel (Generic)")]
    public sealed class EventChannel<T> : ScriptableObject
    {
        private readonly HashSet<Action<T>> _listeners = new();

        public void Raise(T value)
        {
            foreach (var listener in _listeners)
                listener?.Invoke(value);
        }

        public void Subscribe(Action<T> listener) => _listeners.Add(listener);
        public void Unsubscribe(Action<T> listener) => _listeners.Remove(listener);

        public void Clear() => _listeners.Clear();

        private void OnDisable() => Clear();
    }
}
