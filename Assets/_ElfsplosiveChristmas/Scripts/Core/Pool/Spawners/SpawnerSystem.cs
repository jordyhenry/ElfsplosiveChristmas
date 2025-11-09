using System;
using System.Collections.Generic;
using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class SpawnerSystem
    {
        private Dictionary<string, ElfSpawner> _elfSpawnersByType = new();

        public SpawnerSystem(List<ElfSpawner> elfSpawners, Action<Elf> onElfSpawned)
        {
            SetupElfSpawners(elfSpawners, onElfSpawned);
        }

        void SetupElfSpawners(List<ElfSpawner> elfSpawners, Action<Elf> onElfSpawned)
        {
            _elfSpawnersByType.Clear();
            foreach (var elfSpawner in elfSpawners)
            {
                _elfSpawnersByType.Add(elfSpawner.SpawnedElfType, elfSpawner);
                elfSpawner.OnSpawned -= onElfSpawned;
                elfSpawner.OnSpawned += onElfSpawned;
            }
        }

        public void SpawnElfAtPosition(string elfType, Vector3 position)
        {
            if (_elfSpawnersByType.TryGetValue(elfType, out var spawner))
            {
                spawner.SpawnAtPosition(position);
            }
        }

        public void SpawnElf(string elfType)
        {
            if (_elfSpawnersByType.TryGetValue(elfType, out var spawner))
            {
                spawner.Spawn();
            }
        }
    }    
}