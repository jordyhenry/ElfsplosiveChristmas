using System;

namespace ElfsplosiveChristmas.Collision
{
    public class ElfCollisionResolver : ICollisionResolver
    {
        protected Action<Elf> _onElfsFromSameTypeCollide;
        protected Action<Elf, Elf> _onElfsFromDifferentTypeCollide;

        public ElfCollisionResolver(Action<Elf> onElfsFromSameTypeCollide, Action<Elf, Elf> onElfsFromDifferentTypeCollide)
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

            if (e1.ElfData.Type == e2.ElfData.Type)
            {
                _onElfsFromSameTypeCollide?.Invoke(e1);
                return;
            }

            _onElfsFromDifferentTypeCollide?.Invoke(e1, e2);
        }
    }
}