using System;
using ElfsplosiveChristmas.Pool;
using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class Spawner<T> : MonoBehaviour where T : Component
    {
        [Header("Spawner")]
        [SerializeField] protected T prefab;
        [SerializeField] private int poolInitialSize;
        [SerializeField] private int poolMaxCapacity;
        [SerializeField] private bool poolLazyLoading;

        public event Action<T> OnSpawned;
        private ObjectPool<T> _pool;

        void Awake()
        {
            _pool = new ObjectPool<T>(
                factoryMethod: FactoryMethod,
                initialSize: poolInitialSize,
                maxCapacity: poolMaxCapacity,
                lazyLoading: poolLazyLoading
            );
        }

        protected virtual T FactoryMethod()
        {
            var obj = Instantiate(prefab);
            prefab.gameObject.SetActive(false);
            return obj;
        }

        public T Spawn()
        {
            var obj = _pool.Get();
            if (obj == null)
            {
                Debug.LogWarning($"could not get new {nameof(obj)} from pool");
                return null;
            }

            ResetObject(obj);
            OnSpawned?.Invoke(obj);
            return obj;
        }

        public T SpawnAtPosition(Vector3 position)
        {
            var obj = Spawn();
            if (obj != null)
            {
                obj.transform.position = position;
            }
            
            return obj;
        }

        public void Unspawn(T obj)
        {
            obj.gameObject.SetActive(false);

            bool returned = _pool.Return(obj);
            if (!returned)
                Destroy(obj.gameObject);
        }

        protected virtual void ResetObject(T obj)
        {
             var go = obj.gameObject;
            go.SetActive(true);
            
            if (obj is IPoolable poolable)
                poolable.OnResetFromPool();
        }
    }
}