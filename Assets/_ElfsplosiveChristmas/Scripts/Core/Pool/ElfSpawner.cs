using System;
using UnityEngine;

namespace ElfsplosiveChristmas.Pool
{
    public class ElfSpawner : Spawner<Elf>
    {
        [SerializeField] private Transform spawnPoint;
        public string SpawnedElfType => prefab.ElfType;

        protected override Elf FactoryMethod()
        {
            var elf = base.FactoryMethod();
            elf.transform.position = spawnPoint.position;
            elf.transform.rotation = spawnPoint.rotation;
            elf.transform.SetParent(spawnPoint);
            return elf;
        }
    }
}