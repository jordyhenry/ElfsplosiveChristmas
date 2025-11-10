using ElfsplosiveChristmas.Domain;
using UnityEngine;

namespace ElfsplosiveChristmas.Render
{
    public class ElfRenderer : ColorConfigurationRendererApplier
    {
        [Header("Elf Spawner")]
        [SerializeField] private int ShirtMaterialIndex;
        [SerializeField] private int SkirtMaterialIndex;
        [SerializeField] private int ScarfMaterialIndex;
        [SerializeField] private int HatMaterialIndex;
        [SerializeField] private int HatTopMaterialIndex;
        [SerializeField] private int ShoesMaterialIndex;

        public override void Setup(ColorConfiguration colorConfiguration) =>
            Setup(colorConfiguration.ElfColorSchema);
        
        void Setup(ElfColorSchema colorSchema)
        {
            // This is ugly, I'm sorry :(
            SetMaterialColor(ShirtMaterialIndex, colorSchema.ShirtColor);
            SetMaterialColor(SkirtMaterialIndex, colorSchema.SkirtColor);
            SetMaterialColor(ScarfMaterialIndex, colorSchema.ScarfColor);
            SetMaterialColor(HatMaterialIndex, colorSchema.HatColor);
            SetMaterialColor(HatTopMaterialIndex, colorSchema.HatColor);
            SetMaterialColor(ShoesMaterialIndex, colorSchema.ShoesColor);
        }
    }
}

