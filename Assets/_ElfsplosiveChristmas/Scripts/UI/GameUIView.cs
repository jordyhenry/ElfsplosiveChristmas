using System;
using System.Collections.Generic;
using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Spawner;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ElfsplosiveChristmas.UI
{
    public class GameUIView : MonoBehaviour 
    {
        [SerializeField] private ElfSpawnerView elfSpawnerViewPrefab;
        [SerializeField] private Transform elfSpawnerViewContainer;
        [SerializeField] private Button togglePanelButton;
        [SerializeField] private TextMeshProUGUI togglePanelButtonText;

        private bool _isPanelVisible;

        public void Setup(List<Tuple<UIColorScheme, ElfSpawner>> elfSpawnersWithColor)
        {
            foreach (var (color, elfSpawner) in elfSpawnersWithColor)
            {
                var elfSpawnerView = Instantiate(elfSpawnerViewPrefab, elfSpawnerViewContainer);
                elfSpawnerView.Setup(elfSpawner, color);
            }

            elfSpawnerViewContainer.gameObject.SetActive(false);
        }

        void OnEnable() =>
            togglePanelButton.onClick.AddListener(HandleTogglePanelButtonClick);

        void OnDisable() =>
            togglePanelButton.onClick.RemoveListener(HandleTogglePanelButtonClick);
        
        void HandleTogglePanelButtonClick()
        {
            _isPanelVisible = !_isPanelVisible;
            elfSpawnerViewContainer.gameObject.SetActive(_isPanelVisible);
            togglePanelButtonText.text = _isPanelVisible ? "i" : "X";
        }   
    }
}