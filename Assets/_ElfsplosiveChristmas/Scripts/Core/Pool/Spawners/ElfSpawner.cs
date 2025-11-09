using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class ElfSpawner : AutoSpawner<Elf>
    {
        [Header("Elf Spawner")]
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