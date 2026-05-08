using UnityEngine;

namespace _game.Scripts.Events.UnityEvents
{
    using UnityEngine;

    namespace Game.UI.MainMenu
    {
        public class MainMenuControllerUnityEvent : MonoBehaviour
        {
            [SerializeField] private MainMenuViewUnityEvent _mainMenuView;

            private void OnEnable()
            {
                _mainMenuView.StartClicked.AddListener(OnStartClicked);
                _mainMenuView.SettingsClicked.AddListener(OnSettingsClicked);
            }

            private void OnDisable()
            {
                _mainMenuView.StartClicked.RemoveListener(OnStartClicked);
                _mainMenuView.SettingsClicked.RemoveListener(OnSettingsClicked);
            }

            private void OnStartClicked()
            {
                Debug.Log("UnityEvent: Start button clicked.");
            }

            private void OnSettingsClicked()
            {
                Debug.Log("UnityEvent: Settings button clicked.");
            }
        }
    }
}