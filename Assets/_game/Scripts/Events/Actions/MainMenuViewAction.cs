using System;
using UnityEngine;
using UnityEngine.UI;

namespace _game.Scripts.Events.Actions
{
    public class MainMenuViewAction : MonoBehaviour
    {
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _settingsButton;

        public event Action StartClicked;
        public event Action SettingsClicked;

        private void OnEnable()
        {
            _startButton.onClick.AddListener(OnStartButtonClicked);
            _settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        }

        private void OnDisable()
        {
            _startButton.onClick.RemoveListener(OnStartButtonClicked);
            _settingsButton.onClick.RemoveListener(OnSettingsButtonClicked);
        }

        private void OnStartButtonClicked()
        {
            StartClicked?.Invoke();
        }

        private void OnSettingsButtonClicked()
        {
            SettingsClicked?.Invoke();
        }
    }
}
