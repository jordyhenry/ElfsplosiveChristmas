using System.Collections.Generic;
using System.Linq;
using ElfsplosiveChristmas.Collision;
using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Spawner;
using ElfsplosiveChristmas.Updatable;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class StageManager : MonoBehaviour
    {
        [SerializeField] private ColorConfigurationScriptable stageColorConfiguration;
        private CollisionSystem _collisionSystem;
        private SpawnerSystem _spawnerSystem;
        private List<IUpdatableObject> _updatableObjectList = new();

        void Start()
        {
            SetupCollisionSystem();
            SetupSpawners();
            SetupUpdatableObjects();
        }

        void Update()
        {
            var currentUpdatables = _updatableObjectList.ToArray();
            foreach (var updatable in currentUpdatables)
            {
                updatable.UpdateObject(Time.deltaTime);
            }
        }
        
        void SetupUpdatableObjects()
        {
            _updatableObjectList = FindObjectsOfType<MonoBehaviour>()
                .OfType<IUpdatableObject>()
                .ToList();
        }

        void SetupSpawners()
        {
            var elfSpawners = FindObjectsOfType<ElfSpawner>().ToList();
            _spawnerSystem = new(elfSpawners, HandleElfSpawn, stageColorConfiguration);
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
            if (stageColorConfiguration.TryGetColorConfiguration(elf.ElfType, out var colorConfiguration))
            {
                elf.SetColorConfiguration(colorConfiguration);
            }

            _collisionSystem.RegisterNotifier(elf.CollisionNotifier);

            if (!_updatableObjectList.Contains(elf.AI))
            {
                elf.SetupMovement();
                _updatableObjectList.Add(elf.AI);
            }
        }
    }
}