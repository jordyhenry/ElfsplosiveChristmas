using ElfsplosiveChristmas.Domain;
using UnityEngine;

namespace ElfsplosiveChristmas.Render
{
    public abstract class ColorConfigurationRendererApplier : MonoBehaviour
    {
        [Header("Color Configuration Applier")]
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private string _shaderColorPropertyName = "_Color";

        public abstract void Setup(ColorConfiguration colorConfiguration);
        
        public void SetMaterialColor(int materialIndex, Color color)
        {
            var shaderColorPropertyID = Shader.PropertyToID(_shaderColorPropertyName);
            var materialPropertyBlock = new MaterialPropertyBlock();

            targetRenderer.GetPropertyBlock(materialPropertyBlock, materialIndex);
            materialPropertyBlock.SetColor(shaderColorPropertyID, color);
            targetRenderer.SetPropertyBlock(materialPropertyBlock, materialIndex);
        }
    }
}
