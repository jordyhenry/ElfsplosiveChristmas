using System;
using System.Collections.Generic;

namespace ElfsplosiveChristmas.Pool
{
    public class ObjectPool<T> where T : class
    {
        private readonly Func<T> _factoryMethod;
        private readonly Queue<T> _pool = new();
        private readonly int _maxCapacity;
        private readonly bool _lazyLoading;
        private int _totalCreated;

        public int Count => _pool.Count;
        public int TotalCreated => _totalCreated;

        public ObjectPool(Func<T> factoryMethod, int initialSize, int maxCapacity, bool lazyLoading = true)
        {
            _factoryMethod = factoryMethod ?? throw new ArgumentNullException(nameof(factoryMethod));
            _maxCapacity = maxCapacity;
            _lazyLoading = lazyLoading;

            initialSize = Math.Min(initialSize, maxCapacity);

            if (!_lazyLoading)
            {
                for (var i = 0; i < initialSize; i++)
                {
                    _pool.Enqueue(_factoryMethod());
                    _totalCreated++;
                }
            }
        }

        public T Get()
        {
            if (_pool.Count > 0)
                return _pool.Dequeue();

            if (_totalCreated < _maxCapacity)
            {
                _totalCreated++;
                return _factoryMethod();
            }

            return null;
        }
        
        public bool Return(T obj)
        {
            if (_pool.Count >= _maxCapacity)
                return false; // discard extra

            _pool.Enqueue(obj);
            return true;
        }
    }
}
