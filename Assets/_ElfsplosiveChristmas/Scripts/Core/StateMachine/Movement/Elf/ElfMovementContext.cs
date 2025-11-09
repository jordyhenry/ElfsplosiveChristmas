using ElfsplosiveChristmas.State;
using UnityEngine.AI;

public class ElfMovementContext : IWanderStateContext
{
    public NavMeshAgent NavMeshAgent { get; set; }
    public float Radius { get; set; }
    public float DistanceThreshold { get; set; }
    public float WalkingSpeed { get ; set ; }

    public ElfMovementContext(NavMeshAgent navMeshAgent, float awarenessRadius, float distanceThreshold, float walkingSpeed)
    {
        NavMeshAgent = navMeshAgent;
        Radius = awarenessRadius;
        DistanceThreshold = distanceThreshold;
        WalkingSpeed = walkingSpeed;
    }
}
