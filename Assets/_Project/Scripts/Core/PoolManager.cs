using System.Collections.Generic;
using UnityEngine;

namespace Kage.Core
{
    /// <summary>
    /// Global object pool manager. Prevents GC allocs in hot paths.
    /// Register pools at startup; Get/Return from anywhere via ServiceLocator.
    /// </summary>
    public sealed class PoolManager
    {
        private readonly Dictionary<string, ObjectPool> _pools = new();

        public void RegisterPool(string key, ObjectPool pool)
        {
            _pools[key] = pool;
        }

        public T Get<T>(string key) where T : Component
        {
            if (!_pools.TryGetValue(key, out var pool))
                return null;
            return pool.Get<T>();
        }

        public void Return(string key, Component component)
        {
            if (_pools.TryGetValue(key, out var pool))
                pool.Return(component);
        }

        public void Prewarm(string key, int count)
        {
            if (_pools.TryGetValue(key, out var pool))
                pool.Prewarm(count);
        }
    }

    /// <summary>
    /// Generic object pool for a single prefab type.
    /// </summary>
    public sealed class ObjectPool
    {
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly Queue<GameObject> _available = new();
        private readonly List<GameObject> _inUse = new();

        public ObjectPool(GameObject prefab, Transform parent = null, int prewarmCount = 0)
        {
            _prefab = prefab;
            _parent = parent;
            Prewarm(prewarmCount);
        }

        public T Get<T>() where T : Component
        {
            GameObject obj;
            if (_available.Count > 0)
            {
                obj = _available.Dequeue();
                obj.SetActive(true);
            }
            else
            {
                obj = Object.Instantiate(_prefab, _parent);
            }
            _inUse.Add(obj);
            return obj.GetComponent<T>();
        }

        public GameObject Get()
        {
            GameObject obj;
            if (_available.Count > 0)
            {
                obj = _available.Dequeue();
                obj.SetActive(true);
            }
            else
            {
                obj = Object.Instantiate(_prefab, _parent);
            }
            _inUse.Add(obj);
            return obj;
        }

        public void Return(Component component)
        {
            if (component == null) return;
            Return(component.gameObject);
        }

        public void Return(GameObject obj)
        {
            if (!_inUse.Remove(obj)) return;
            obj.SetActive(false);
            _available.Enqueue(obj);
        }

        public void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var obj = Object.Instantiate(_prefab, _parent);
                obj.SetActive(false);
                _available.Enqueue(obj);
            }
        }

        public int AvailableCount => _available.Count;
        public int InUseCount => _inUse.Count;
    }
}
