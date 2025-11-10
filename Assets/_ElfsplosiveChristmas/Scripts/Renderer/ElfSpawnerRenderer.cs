using ElfsplosiveChristmas.Domain;
using UnityEngine;

namespace ElfsplosiveChristmas.Render
{
    public class ElfSpawnerRenderer : ColorConfigurationRendererApplier
    {
        [Header("Elf Spawner Renderer")]
        [SerializeField] private int TopMaterialIndex;
        [SerializeField] private int Color1MaterialIndex;
        [SerializeField] private int Color2MaterialIndex;

        public override void Setup(ColorConfiguration colorConfiguration) =>
            Setup(colorConfiguration.ElfSpawnerColorSchema);

        public void Setup(ElfSpawnerColorSchema colorSchema)
        {
            // This is ugly, I'm sorry :(
            SetMaterialColor(TopMaterialIndex, colorSchema.TopColor);
            SetMaterialColor(Color1MaterialIndex, colorSchema.Color1);
            SetMaterialColor(Color2MaterialIndex, colorSchema.Color2);
        }
    }
}
