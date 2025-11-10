using System.Collections.Generic;
using System.Linq;
using ElfsplosiveChristmas.Collision;
using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Spawner;
using ElfsplosiveChristmas.UI;
using ElfsplosiveChristmas.Updatable;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class StageManager : MonoBehaviour
    {
        [SerializeField] private ColorConfigurationScriptable stageColorConfiguration;
        [SerializeField] private ViewCollection viewCollection;
        private CollisionSystem _collisionSystem;
        private SpawnerSystem _spawnerSystem;
        private List<IUpdatableObject> _updatableObjectList = new();
        private ViewControllerFactory _viewControllerFactory;
        private GameUIViewController _gameUIViewController;

        void Start()
        {
            _viewControllerFactory = new(viewCollection);
            _gameUIViewController = _viewControllerFactory.CreateGameUIViewController();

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

        void HandleCollisionBetweenElfsFromSameType(Elf e1, Elf e2)
        {
            var spawnPosition = (e1.transform.position + e2.transform.position) / 2;
            _spawnerSystem.SpawnElfAtPosition(e1.ElfType, spawnPosition);
        }

        void HandleCollisionBetweenElfsFromDifferentType(Elf e1, Elf e2)
        {
            _spawnerSystem.UnspawnElf(e1);
            _spawnerSystem.UnspawnElf(e2);
        }

        void HandleElfSpawn(Elf elf)
        {
            if (stageColorConfiguration.TryGetColorConfiguration(elf.ElfType, out var colorConfiguration))
            {
                elf.SetColorConfiguration(colorConfiguration);
            }

            _collisionSystem.RegisterNotifier(elf.CollisionNotifier);

            if (!_updatableObjectList.Contains(elf))
            {
                elf.SetupMovement();
                _updatableObjectList.Add(elf);
            }
        }
    }
}