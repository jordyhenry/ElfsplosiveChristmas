using System;
using System.Collections.Generic;
using System.Linq;
using ElfsplosiveChristmas.Domain;
using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class SpawnerSystem
    {
        private Dictionary<ColorTypeEnum, ElfSpawner> _elfSpawnersByType = new();

        public SpawnerSystem(List<ElfSpawner> elfSpawners, Action<Elf> onElfSpawned, ColorConfigurationScriptable stageColorConfiguration)
        {
            SetupElfSpawners(elfSpawners, onElfSpawned, stageColorConfiguration);
        }

        void SetupElfSpawners(List<ElfSpawner> elfSpawners, Action<Elf> onElfSpawned, ColorConfigurationScriptable stageColorConfiguration)
        {
            _elfSpawnersByType.Clear();
            foreach (var elfSpawner in elfSpawners)
            {
                _elfSpawnersByType.Add(elfSpawner.SpawnedElfType, elfSpawner);
                if (stageColorConfiguration.TryGetColorConfiguration(elfSpawner.SpawnedElfType, out var colorConfiguration))
                {
                    elfSpawner.SetColorConfiguration(colorConfiguration);
                }
                elfSpawner.OnSpawned -= onElfSpawned;
                elfSpawner.OnSpawned += onElfSpawned;
            }
        }

        public void SpawnElfAtPosition(ColorTypeEnum elfType, Vector3 position)
        {
            if (_elfSpawnersByType.TryGetValue(elfType, out var spawner))
            {
                spawner.SpawnAtPosition(position);
            }
        }

        public void SpawnElf(ColorTypeEnum elfType)
        {
            if (_elfSpawnersByType.TryGetValue(elfType, out var spawner))
            {
                spawner.Spawn();
            }
        }

        public void UnspawnElf(Elf elf)
        {
            if (_elfSpawnersByType.TryGetValue(elf.ElfType, out var spawner))
            {
                spawner.Unspawn(elf);
            }
        }

        public List<ElfSpawner> GetActiveElfSpawners() => _elfSpawnersByType.Values.ToList();
    }    
}