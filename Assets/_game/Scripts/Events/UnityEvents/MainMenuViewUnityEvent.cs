using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace _game.Scripts.Events.UnityEvents
{
    
    
    //Personally I don't like using UnityEvent, as they are significantly slower.
    //It can be useful, when you need to manage something in inspector,
    //But Actions are much easier to understand/use.
    public class MainMenuViewUnityEvent : MonoBehaviour
    {
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _settingsButton;

        
        
        //If  readonly added (which makes sense in our case)
        //UnityEvents are not even seen in inspector 
        public readonly UnityEvent StartClicked = new();
        public readonly UnityEvent SettingsClicked = new();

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
            StartClicked.Invoke();
        }

        private void OnSettingsButtonClicked()
        {
            SettingsClicked.Invoke();
        }
    }
}