using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Render;
using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class ElfSpawner : AutoSpawner<Elf>
    {
        [Header("Elf Spawner")]
        [SerializeField] private ElfDataScriptable elfData;
        [SerializeField] private ElfSpawnerRenderer elfSpawnerRenderer;
        [SerializeField] private Transform spawnPoint;
        public ColorTypeEnum SpawnedElfType => elfData.Data.ColorType;
        
        public float SpawnRate
        {
            get => spawnIntervalInSeconds;
            set => spawnIntervalInSeconds = value;
        }

        public void SetColorConfiguration(ColorConfiguration colorConfiguration) =>
            elfSpawnerRenderer.Setup(colorConfiguration);

        protected override Elf FactoryMethod()
        {
            var elf = base.FactoryMethod();
            elf.transform.position = spawnPoint.position;
            elf.transform.rotation = spawnPoint.rotation;
            elf.transform.SetParent(spawnPoint);
            elf.Setup(elfData.Data);
            return elf;
        }

        protected override void ResetObject(Elf elf)
        {
            elf.transform.position = spawnPoint.position;
            elf.transform.rotation = spawnPoint.rotation;
            base.ResetObject(elf);
        }
    }
}
