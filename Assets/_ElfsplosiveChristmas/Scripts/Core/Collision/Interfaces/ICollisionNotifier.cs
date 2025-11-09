using System;

namespace ElfsplosiveChristmas.Collision
{
    public interface ICollisionNotifier
    {
        public event Action<object, object> OnCollided;
    }
}