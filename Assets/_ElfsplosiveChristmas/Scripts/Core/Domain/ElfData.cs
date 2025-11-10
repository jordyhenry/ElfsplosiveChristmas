using System;

namespace ElfsplosiveChristmas.Domain
{
    [Serializable]
    public class ElfData
    {
        public ColorTypeEnum ColorType;
        public float AwarenessRadius;
        public float ArriveDistanceThreshold;
        public float WalkingSpeed;
        public float CollisionCooldown;
    }
}
