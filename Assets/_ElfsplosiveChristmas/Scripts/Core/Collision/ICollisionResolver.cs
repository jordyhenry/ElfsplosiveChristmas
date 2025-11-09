namespace ElfsplosiveChristmas.Collision
{
    public interface ICollisionResolver
    {
        bool CanResolve(object a, object b);
        void Resolve(object a, object b);
    }
}