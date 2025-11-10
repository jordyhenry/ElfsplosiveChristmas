using System;
using ElfsplosiveChristmas;
using ElfsplosiveChristmas.Collision;
using ElfsplosiveChristmas.Domain;
using NUnit.Framework;
using UnityEngine;

public class ElfCollisionResolverTests
{
    Elf CreateElfOfType(ColorTypeEnum elfType, float collisionCooldown = 0f)
    {
        var go = new GameObject();
        var elf = go.AddComponent<Elf>();
        elf.Setup(new () {
            ColorType = elfType,
            CollisionCooldown = collisionCooldown
        });
        return elf;
    }

    ElfCollisionResolver CreateResolver(Action<Elf, Elf> c1, Action<Elf, Elf> c2) =>
        new ElfCollisionResolver(c1, c2);


    [Test]
    public void ElfsFromSameTypeEmitRightEvent()
    {
        var elfsFromSameTypeCollided = false;
        var elfsFromDifferentTypeCollided = false;
        var elfCollisionResolver = CreateResolver(
            (_, _) => { elfsFromSameTypeCollided = true; },
            (_, _) => { elfsFromDifferentTypeCollided = true; }
        );

        var e1 = CreateElfOfType(ColorTypeEnum.Red);
        var e2 = CreateElfOfType(ColorTypeEnum.Red);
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
            (_, _) => { elfsFromSameTypeCollided = true; },
            (_, _) => { elfsFromDifferentTypeCollided = true; }
        );

        var e1 = CreateElfOfType(ColorTypeEnum.Red);
        var e2 = CreateElfOfType(ColorTypeEnum.Green);
        elfCollisionResolver.Resolve(e1, e2);

        Assert.True(elfsFromDifferentTypeCollided);
        Assert.False(elfsFromSameTypeCollided);
    }

    [Test]
    public void ElfCollisionIsResolvedOnce()
    {
        var collisionResolvedCount = 0;
        var elfCollisionResolver = CreateResolver(
            (_, _) => { collisionResolvedCount++; },
            null
        );

        var e1 = CreateElfOfType(ColorTypeEnum.Red);
        var e2 = CreateElfOfType(ColorTypeEnum.Red);
        elfCollisionResolver.Resolve(e1, e2);
        elfCollisionResolver.Resolve(e2, e1);

        Assert.AreEqual(1, collisionResolvedCount);
    }

    [Test]
    public void ElfCollisionResolverCanResolveForTwoDifferentElfs()
    {
        var elfCollisionResolver = new ElfCollisionResolver(null, null);

        var elf1 = CreateElfOfType(ColorTypeEnum.Red);
        var elf2 = CreateElfOfType(ColorTypeEnum.Red);
        
        Assert.True(elfCollisionResolver.CanResolve(elf1, elf2));
    }

    [Test]
    public void ElfCollisionResolverCannotResolveForCollisionWithOneElf()
    {
        var elfCollisionResolver = new ElfCollisionResolver(null, null);

        var elf1 = CreateElfOfType(ColorTypeEnum.Red);
        Assert.False(elfCollisionResolver.CanResolve(elf1, elf1));
    }

    [Test]
    public void ElfCollisionResolverCannotResolveForCollisionWithWrongTypes()
    {
        var elfCollisionResolver = new ElfCollisionResolver(null, null);

        var elf1 = CreateElfOfType(ColorTypeEnum.Red);
        var rigidbody = elf1.gameObject.AddComponent<Rigidbody>();

        Assert.False(elfCollisionResolver.CanResolve(elf1, rigidbody));
    }

    [Test]
    public void ElfCollisionResolverCannotResolveIfBothElfsAreOnCooldown()
    {
        var elfCollisionResolver = new ElfCollisionResolver(null, null);

        var elf1 = CreateElfOfType(ColorTypeEnum.Red, 5f);
        var elf2 = CreateElfOfType(ColorTypeEnum.Red, 5f);

        Assert.False(elfCollisionResolver.CanResolve(elf1, elf2));
    }
    
    [Test]
    public void ElfCollisionResolverCannotResolveIfAtLeastOneElfIsNotOnCooldown()
    {
        var elfCollisionResolver = new ElfCollisionResolver(null, null);

        var elf1 = CreateElfOfType(ColorTypeEnum.Red);
        var elf2 = CreateElfOfType(ColorTypeEnum.Red, 5f);

        Assert.False(elfCollisionResolver.CanResolve(elf1, elf2));
        Assert.False(elfCollisionResolver.CanResolve(elf2, elf1));
    }
}
