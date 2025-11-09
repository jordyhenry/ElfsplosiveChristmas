using System.Linq;
using ElfsplosiveChristmas.Collision;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class StageManager : MonoBehaviour
    {
        void Start()
        {
            SetupCollisionSystem();   
        }

        void SetupCollisionSystem()
        {
            var collisionResolver = new ElfCollisionResolver(HandleCollisionBetweenElfsFromSameType, HandleCollisionBetweenElfsFromDifferentType);
            var collisionSystem = new CollisionSystem();
            var elfsInScene = FindObjectsOfType<ElfCollisionNotifier>().ToList();

            foreach (var elf in elfsInScene)
            {
                collisionSystem.RegisterNotifier(elf);
            }
            collisionSystem.RegisterResolver(collisionResolver);
        }

        void HandleCollisionBetweenElfsFromSameType(Elf elfTemplate)
        {
            Debug.Log($"spawn elf {elfTemplate.ElfData.Type}");
        }
        
        void HandleCollisionBetweenElfsFromDifferentType(Elf e1, Elf e2)
        {
            Debug.Log($"explode elf {e1.name}");
            Debug.Log($"explode elf {e2.name}");
        }
    }
}