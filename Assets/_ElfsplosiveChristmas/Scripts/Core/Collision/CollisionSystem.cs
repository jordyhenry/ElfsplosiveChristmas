using System.Collections.Generic;
using System.Linq;

namespace ElfsplosiveChristmas.Collision
{
    public class CollisionSystem
    {
        private readonly List<ICollisionResolver> _collisionResolvers = new();

        public void RegisterResolver(ICollisionResolver resolver)
        {
            if (!_collisionResolvers.Contains(resolver))
                _collisionResolvers.Add(resolver);
        }

        public void RegisterNotifier(ICollisionNotifier notifier)
        {
            notifier.OnCollided -= HandleCollision;
            notifier.OnCollided += HandleCollision;
        }

        private void HandleCollision(object a, object b)
        {
            var resolver = _collisionResolvers.FirstOrDefault(r => r.CanResolve(a, b));
            resolver?.Resolve(a, b);
        }
    }
}