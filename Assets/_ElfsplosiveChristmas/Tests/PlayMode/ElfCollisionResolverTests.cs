using System;
using ElfsplosiveChristmas;
using ElfsplosiveChristmas.Collision;
using NUnit.Framework;
using UnityEngine;

public class ElfCollisionResolverTests
{
    Elf CreateElfOfType(string elfType)
    {
        var go = new GameObject();
        var elf = go.AddComponent<Elf>();
        elf.Setup(new () { Type = elfType });
        return elf;
    }

    ElfCollisionResolver CreateResolver(Action<Elf> c1, Action<Elf, Elf> c2) =>
        new ElfCollisionResolver(c1, c2);


    [Test]
    public void ElfsFromSameTypeEmitRightEvent()
    {
        var elfsFromSameTypeCollided = false;
        var elfsFromDifferentTypeCollided = false;
        var elfCollisionResolver = CreateResolver(
            (_) => { elfsFromSameTypeCollided = true; },
            (_, _) => { elfsFromDifferentTypeCollided = true; }
        );

        var e1 = CreateElfOfType("elf");
        var e2 = CreateElfOfType("elf");
        elfCollisionResolver.Resolve(e1, e2);

        Assert.True(elfsFromSameTypeCollided);
        Assert.False(elfsFromDifferentTypeCollided);
    }

    [Test]
    public void ElfsFromDifferentTypeEmitRightEvent()
    {
        var elfsFromSameTypeCollided = false;
        var elfsFromDifferentTypeCollided = false;
        var elfCollisionResolver = CreateResolver(
            (_) => { elfsFromSameTypeCollided = true; },
            (_, _) => { elfsFromDifferentTypeCollided = true; }
        );

        var e1 = CreateElfOfType("elf1");
        var e2 = CreateElfOfType("elf2");
        elfCollisionResolver.Resolve(e1, e2);

        Assert.True(elfsFromDifferentTypeCollided);
        Assert.False(elfsFromSameTypeCollided);
    }

    [Test]
    public void ElfCollisionIsResolvedOnce()
    {
        var collisionResolvedCount = 0;
        var elfCollisionResolver = CreateResolver(
            (_) => { collisionResolvedCount++; },
            null
        );

        var e1 = CreateElfOfType("elf");
        var e2 = CreateElfOfType("elf");
        elfCollisionResolver.Resolve(e1, e2);
        elfCollisionResolver.Resolve(e2, e1);

        Assert.AreEqual(1, collisionResolvedCount);
    }

    [Test]
    public void ElfCollisionResolverCanOnlyResolveRightTypes()
    {
        var elfCollisionResolver = new ElfCollisionResolver(null, null);

        var go = new GameObject();
        var elf1 = go.AddComponent<Elf>();
        var elf2 = go.AddComponent<Elf>();
        var rigidbody = go.AddComponent<Rigidbody>();

        Assert.True(elfCollisionResolver.CanResolve(elf1, elf2));
        Assert.False(elfCollisionResolver.CanResolve(elf1, elf1)); // cannot resolve collision with itself
        Assert.False(elfCollisionResolver.CanResolve(elf1, rigidbody));
    }
}
