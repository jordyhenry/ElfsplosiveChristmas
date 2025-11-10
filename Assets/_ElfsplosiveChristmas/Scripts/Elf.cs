using ElfsplosiveChristmas.Collision;
using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Pool;
using ElfsplosiveChristmas.Render;
using ElfsplosiveChristmas.State;
using ElfsplosiveChristmas.Updatable;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class Elf : MonoBehaviour, IPoolable, IUpdatableObject
    {
        [SerializeField] private ElfCollisionNotifier collisionNotifier;
        [SerializeField] private ElfAI elfAI;
        [SerializeField] private ElfRenderer elfRenderer;
        
        private ElfData _elfData;
        private float timeSinceLastCollision;
        
        public ElfCollisionNotifier CollisionNotifier { get => collisionNotifier; }
        public ElfAI AI => elfAI;
        public ColorTypeEnum ElfType => _elfData.ColorType;
        public bool IsOnCollisionCooldown => timeSinceLastCollision < _elfData.CollisionCooldown;

        public void Setup(ElfData data)
        {
            _elfData = data;
        }

        public void SetColorConfiguration(ColorConfiguration colorConfiguration)
        {
            elfRenderer.Setup(colorConfiguration);
        }

        public void SetupMovement()
        {
            AI.Setup(_elfData);
        }

        public void OnResetFromPool()
        {
        }

        public void UpdateObject(float deltaTime)
        {
            timeSinceLastCollision += deltaTime;
            AI.UpdateStateMachine(deltaTime);
        }

        public void ResetCollisionCooldown()
        {
            timeSinceLastCollision = 0f;
        }
    }
}