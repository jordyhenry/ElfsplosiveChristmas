using ElfsplosiveChristmas.Collision;
using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Pool;
using ElfsplosiveChristmas.State;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class Elf : MonoBehaviour, IPoolable
    {
        [SerializeField] private ElfCollisionNotifier collisionNotifier;
        [SerializeField] private ElfAI elfAI;
        [SerializeField] private ElfData elfData;

        private ElfData _elfData;
        public ElfCollisionNotifier CollisionNotifier { get => collisionNotifier; }
        public ElfAI AI => elfAI;
        public ColorTypeEnum ElfType => _elfData.ColorType;

        public void Setup(ElfData data)
        {
            _elfData = data;
        }
        
        public void SetupMovement()
        {
            AI.Setup(_elfData);
        }

        public void OnResetFromPool()
        {
        }
    }
}