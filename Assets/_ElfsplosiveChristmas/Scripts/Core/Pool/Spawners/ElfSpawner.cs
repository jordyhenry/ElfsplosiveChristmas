using ElfsplosiveChristmas.Domain;
using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class ElfSpawner : AutoSpawner<Elf>
    {
        [Header("Elf Spawner")]
        [SerializeField] private ElfDataScriptable elfData;
        [SerializeField] private Transform spawnPoint;
        public ColorTypeEnum SpawnedElfType => elfData.Data.ColorType;

        protected override Elf FactoryMethod()
        {
            var elf = base.FactoryMethod();
            elf.transform.position = spawnPoint.position;
            elf.transform.rotation = spawnPoint.rotation;
            elf.transform.SetParent(spawnPoint);
            elf.Setup(elfData.Data);
            return elf;
        }
    }
}
