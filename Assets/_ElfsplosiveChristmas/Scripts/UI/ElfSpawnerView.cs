using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Spawner;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ElfsplosiveChristmas.UI
{
    public class ElfSpawnerView : MonoBehaviour
    {
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Slider spawnRateSlider;
        [SerializeField] private TextMeshProUGUI spawnRateText;
        [SerializeField] private Image sliderFillImage;

        private ElfSpawner _elfSpawner;

        public void Setup(ElfSpawner elfSpawner, UIColorScheme colorScheme)
        {
            _elfSpawner = elfSpawner;
            spawnRateSlider.value = _elfSpawner.SpawnRate;
            backgroundImage.color = colorScheme.BackgroundColor;
            sliderFillImage.color = colorScheme.SliderFillColor;
        }

        void OnEnable() =>
            spawnRateSlider.onValueChanged.AddListener(HandleSpawnRateChange);
        
        void OnDisable() =>
            spawnRateSlider.onValueChanged.RemoveListener(HandleSpawnRateChange);

        void HandleSpawnRateChange(float newSpawnRate)
        {
            spawnRateText.text = $"{newSpawnRate:00}";
            _elfSpawner.SpawnRate = newSpawnRate;
        }
    }
}
