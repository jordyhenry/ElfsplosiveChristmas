using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Updatable;
using UnityEngine;
using UnityEngine.AI;

namespace ElfsplosiveChristmas.State
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class ElfAI : MonoBehaviour, IUpdatableObject
    {
        private NavMeshAgent _navMeshAgent;
        private StateMachine _stateMachine;
        private ElfMovementContext _context;

        public void Setup(ElfData elfData)
        {
            _navMeshAgent = GetComponent<NavMeshAgent>();

            _context = new ElfMovementContext(
                _navMeshAgent,
                elfData.AwarenessRadius,
                elfData.ArriveDistanceThreshold,
                elfData.WalkingSpeed
            );

            _stateMachine = new();
            StartWander();
        }

        public void UpdateObject(float deltaTime)
        {
            _stateMachine?.UpdateState(deltaTime);
        }

        void StartWander() =>
            _stateMachine.ChangeState(new WanderState(_context));

        void OnDrawGizmos()
        {
            if (Application.isPlaying && _context != null)
            {
                Gizmos.DrawWireSphere(transform.position, _context.Radius);    
            }
        }
    }
}
