using ElfsplosiveChristmas.Extensions;
using UnityEngine.AI;

namespace ElfsplosiveChristmas.State
{
    public interface IWanderStateContext
    {
        NavMeshAgent NavMeshAgent { get; set; }
        float Radius { get; set; }
        float DistanceThreshold { get; set; }
        float WalkingSpeed { get; set; }
    }

    public class WanderState : IState
    {
        private NavMeshAgent _navMeshAgent;
        private float _radius;
        private float _distanceThreshold;
        private float _walkingSpeed;

        public WanderState(IWanderStateContext ctx)
        {
            _navMeshAgent = ctx.NavMeshAgent;
            _radius = ctx.Radius;
            _distanceThreshold = ctx.DistanceThreshold;
            _walkingSpeed = ctx.WalkingSpeed;
        }

        public void OnEnter()
        {
            _navMeshAgent.speed = _walkingSpeed;
            _navMeshAgent.ChooseRandomDestinationInNavMeshWithinRadius(_radius);
        }
            
        
        public void OnUpdate(float deltaTime)
        {
            if (_navMeshAgent.ArrivedDestination(_distanceThreshold))
            {
                _navMeshAgent.ChooseRandomDestinationInNavMeshWithinRadius(_radius);
            }
        }

        public void OnExit()
        {
        }
    }
}