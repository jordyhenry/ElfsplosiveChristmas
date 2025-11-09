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

        public ElfCollisionNotifier CollisionNotifier { get => collisionNotifier; }
        public ElfAI AI => elfAI;
        public string ElfType => elfData.Type;

        public void Setup(ElfData data)
        {
            elfData = data;
        }
        
        public void SetupMovement()
        {
            AI.Setup(elfData);
        }

        public void OnResetFromPool()
        {
        }
    }
}