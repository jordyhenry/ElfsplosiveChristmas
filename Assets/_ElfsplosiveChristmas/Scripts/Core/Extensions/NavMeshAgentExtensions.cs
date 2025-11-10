using UnityEngine;
using UnityEngine.AI;

namespace ElfsplosiveChristmas.Extensions
{
    public static class NavMeshAgentExtensions
    {
        public static void ChooseRandomDestinationInNavMeshWithinRadius(this NavMeshAgent navMeshAgent, float radius)
        {
            var randomPoint = (Random.insideUnitSphere * radius) + navMeshAgent.transform.position;
            if (NavMesh.SamplePosition(randomPoint, out var navMeshHit, radius, 1))
            {
                navMeshAgent.destination = navMeshHit.position;
            }
        }

        public static bool ArrivedDestination(this NavMeshAgent navMeshAgent, float arriveDestinationDistanceThreshold)
            => navMeshAgent.isOnNavMesh && navMeshAgent.remainingDistance < arriveDestinationDistanceThreshold;
    }
}
