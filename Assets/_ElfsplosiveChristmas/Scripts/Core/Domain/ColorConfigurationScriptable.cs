using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ElfsplosiveChristmas.Domain
{
    [CreateAssetMenu(fileName = "Color Configuration", menuName = "Elfsploding Christmas/Color Configuration")]
    public class ColorConfigurationScriptable : ScriptableObject
    {
        [SerializeField] private List<ColorConfiguration> colorConfigurations;
        private Dictionary<ColorTypeEnum, ColorConfiguration> colorConfigurationsByColorType;

        private Dictionary<ColorTypeEnum, ColorConfiguration> ColorConfigurationsByColorType
        {
            get
            {
                if (colorConfigurationsByColorType == null)
                {
                    colorConfigurationsByColorType = colorConfigurations
                     .ToDictionary(e => e.ColorType, e => e);
                }
                
                return colorConfigurationsByColorType;
            }
        }

        public bool TryGetColorConfiguration(ColorTypeEnum colorType, out ColorConfiguration colorConfiguration) =>
            ColorConfigurationsByColorType.TryGetValue(colorType, out colorConfiguration);
    }
}