using System.Linq;
using System.Threading.Tasks;
using ElfsplosiveChristmas.Collision;
using ElfsplosiveChristmas.Pool;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class StageManager : MonoBehaviour
    {
        private CollisionSystem _collisionSystem;
        private SpawnerSystem _spawnerSystem;
        
        async void Start()
        {
            SetupCollisionSystem();
            SetupSpawners();

            await Task.Delay(1000);
            _spawnerSystem.SpawnElf("elf");
            await Task.Delay(1000);
            _spawnerSystem.SpawnElfAtPosition("elf", Vector3.zero);
        }
        
        void SetupSpawners()
        {
            var elfSpawners = FindObjectsOfType<ElfSpawner>().ToList();
            _spawnerSystem = new(elfSpawners, HandleElfSpawn);
        }

        void SetupCollisionSystem()
        {
            var collisionResolver = new ElfCollisionResolver(HandleCollisionBetweenElfsFromSameType, HandleCollisionBetweenElfsFromDifferentType);
            _collisionSystem = new CollisionSystem();
            _collisionSystem.RegisterResolver(collisionResolver);
        }

        void HandleCollisionBetweenElfsFromSameType(Elf elfTemplate)
        {
            Debug.Log($"spawn elf {elfTemplate.ElfType}");
        }

        void HandleCollisionBetweenElfsFromDifferentType(Elf e1, Elf e2)
        {
            Debug.Log($"explode elf {e1.name}");
            Debug.Log($"explode elf {e2.name}");
        }
        
        void HandleElfSpawn(Elf elf)
        {
            _collisionSystem.RegisterNotifier(elf.CollisionNotifier);
        }
    }
}