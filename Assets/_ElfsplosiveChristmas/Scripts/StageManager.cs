using System;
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
            SetupCollisionSystem();
            SetupSpawners();
            SetupUpdatableObjects();
            SetupGameUIView();
        }

        void Update()
        {
            var updatablesSnapshot = _updatableObjectList.ToArray();
            foreach (var updatable in updatablesSnapshot)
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
            _spawnerSystem = new(elfSpawners, stageColorConfiguration, HandleElfSpawn);
        }

        void SetupCollisionSystem()
        {
            var collisionResolver = new ElfCollisionResolver(HandleCollisionBetweenElfsFromSameType, HandleCollisionBetweenElfsFromDifferentType);
            _collisionSystem = new CollisionSystem();
            _collisionSystem.RegisterResolver(collisionResolver);
        }

        void SetupGameUIView()
        {
             _viewControllerFactory = new(viewCollection);
            _gameUIViewController = _viewControllerFactory.CreateGameUIViewController();

            var elfSpawnerWithColor = new List<Tuple<UIColorScheme, ElfSpawner>>();
            var activeElfSpawners = _spawnerSystem.GetActiveElfSpawners();
            foreach(var elfSpawner in activeElfSpawners)
            {
                if (stageColorConfiguration.TryGetColorConfiguration(elfSpawner.SpawnedElfType, out var colorConfiguration))
                {
                    elfSpawnerWithColor.Add(new (colorConfiguration.UIColorScheme, elfSpawner));   
                }
            }

            _gameUIViewController.ShowView(elfSpawnerWithColor);
        }

        void HandleCollisionBetweenElfsFromSameType(Elf e1, Elf e2)
        {
            var spawnPosition = (e1.transform.position + e2.transform.position) / 2;
            _spawnerSystem.SpawnElfAtPosition(e1.ElfType, spawnPosition);
        }

        void HandleCollisionBetweenElfsFromDifferentType(Elf e1, Elf e2)
        {
            // todo: explosionSpawner.Spawn()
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