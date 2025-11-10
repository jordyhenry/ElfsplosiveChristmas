using System;
using System.Numerics;

namespace ElfsplosiveChristmas.Collision
{
    public class ElfCollisionResolver : ICollisionResolver
    {
        protected Action<Elf, Elf> _onElfsFromSameTypeCollide;
        protected Action<Elf, Elf> _onElfsFromDifferentTypeCollide;

        public ElfCollisionResolver(Action<Elf, Elf> onElfsFromSameTypeCollide, Action<Elf, Elf> onElfsFromDifferentTypeCollide)
        {
            _onElfsFromDifferentTypeCollide = onElfsFromDifferentTypeCollide;
            _onElfsFromSameTypeCollide = onElfsFromSameTypeCollide;
        }

        public bool CanResolve(object a, object b) => a is Elf && b is Elf && a != b;

        public void Resolve(object a, object b) =>
            Resolve((Elf)a, (Elf)b);

        protected virtual void Resolve(Elf e1, Elf e2)
        {
            if (e1.GetInstanceID() < e2.GetInstanceID())
            {
                return; // prevent resolving the same collision twice
            }

            if (e1.ElfType == e2.ElfType)
            {
                _onElfsFromSameTypeCollide?.Invoke(e1, e2);
                return;
            }

            _onElfsFromDifferentTypeCollide?.Invoke(e1, e2);
        }
    }
}