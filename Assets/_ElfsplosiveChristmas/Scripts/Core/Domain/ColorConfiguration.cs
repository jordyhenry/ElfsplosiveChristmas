using System;
using ElfsplosiveChristmas.Spawner;
using UnityEngine;


namespace ElfsplosiveChristmas.Domain
{
    public enum ColorTypeEnum
    {
        Red,
        Green,
        Blue,
        Yellow,
    }

    [Serializable]
    public struct ElfColorSchema
    {
        public Color ShirtColor;
        public Color SkirtColor;
        public Color HatColor;
        public Color ShoesColor;
        public Color ScarfColor;
    }

    [Serializable]
    public struct ElfSpawnerColorSchema
    {
        public Color TopColor;
        public Color Color1;
        public Color Color2;
    }

    [Serializable]
    public struct UIColorScheme
    {
        public Color BackgroundColor;
        public Color SliderFillColor;
    }

    [Serializable]
    public class ColorConfiguration
    {
        public ColorTypeEnum ColorType;

        public ElfColorSchema ElfColorSchema;
        public ElfSpawnerColorSchema ElfSpawnerColorSchema;
        public UIColorScheme UIColorScheme;
    }
}
