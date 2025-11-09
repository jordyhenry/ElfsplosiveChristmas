using System;

namespace ElfsplosiveChristmas.Domain
{
    [Serializable]
    public class ElfData
    {
        public string Type;
        public float AwarenessRadius;
        public float ArriveDistanceThreshold;
        public float WalkingSpeed;
    }
}
