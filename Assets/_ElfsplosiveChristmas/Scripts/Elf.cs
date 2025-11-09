using ElfsplosiveChristmas.Collision;
using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Pool;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class Elf : MonoBehaviour, IPoolable
    {
        [SerializeField] private ElfCollisionNotifier collisionNotifier;
        [SerializeField] private ElfData elfData;

        public ElfCollisionNotifier CollisionNotifier { get => collisionNotifier; }
        public string ElfType => elfData.Type;
        
        public void Setup(ElfData data)
        {
            elfData = data;
        }

        public void OnResetFromPool()
        {
        }
    }
}