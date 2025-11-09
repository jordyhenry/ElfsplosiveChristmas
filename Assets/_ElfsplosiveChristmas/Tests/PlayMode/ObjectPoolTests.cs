using System.Collections.Generic;
using ElfsplosiveChristmas.Pool;
using NUnit.Framework;
using UnityEditor.VersionControl;

public class ObjectPoolTests
{
    class Dummy { }

    [Test]
    public void PoolShouldReuseObjects()
    {
        int created = 0;
        var pool = new ObjectPool<Dummy>(
            factoryMethod: () => { created++; return new Dummy(); },
            initialSize: 2,
            maxCapacity: 3
        );

        var a = pool.Get();
        var b = pool.Get();
        pool.Return(a);
        var c = pool.Get();

        Assert.AreEqual(2, created);
        Assert.AreSame(a, c);
    }

    [Test]
    public void PoolShouldNotExceedMaxCapacity()
    {
        int created = 0;
        var pool = new ObjectPool<Dummy>(
            factoryMethod: () => { created++; return new Dummy(); },
            initialSize: 10,
            maxCapacity: 3,
            lazyLoading: false
        );
        Assert.AreEqual(3, created);

        created = 0;
        pool = new ObjectPool<Dummy>(
            factoryMethod: () => { created++; return new Dummy(); },
            initialSize: 0,
            maxCapacity: 3
        );
        Assert.AreEqual(0, created);

        pool.Get();
        pool.Get();
        pool.Get();
        pool.Get();
        Assert.AreEqual(3, created);
    }
    
    [Test]
    public void PoolShouldKeepCreatingObjectsUntilReachMaxCapacity()
    {
        var maxCapacity = 5;
        var dummies = new List<Dummy>();
        var pool = new ObjectPool<Dummy>(
            factoryMethod: () => {
                var dummy = new Dummy();
                dummies.Add(dummy);
                return dummy;
            },
            initialSize: 3,
            maxCapacity: maxCapacity,
            lazyLoading: false
        );
        Assert.AreEqual(3, dummies.Count);

        for (var i = 0; i < maxCapacity; i++)
            pool.Get();

        Assert.AreEqual(5, dummies.Count);
    }
}
