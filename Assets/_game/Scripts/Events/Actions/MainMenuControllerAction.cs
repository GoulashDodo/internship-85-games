using UnityEngine;

namespace _game.Scripts.Events.Actions
{
    
    
    public class MainMenuControllerAction : MonoBehaviour
    {
        [SerializeField] private MainMenuViewAction _mainMenuView;

        private void OnEnable()
        {
            _mainMenuView.StartClicked += OnStartClicked;
            _mainMenuView.SettingsClicked += OnSettingsClicked;
        }

        private void OnDisable()
        {
            _mainMenuView.StartClicked -= OnStartClicked;
            _mainMenuView.SettingsClicked -= OnSettingsClicked;
        }

        private void OnStartClicked()
        {
            Debug.Log("Action: Start button clicked.");
        }

        private void OnSettingsClicked()
        {
            Debug.Log("Action: Settings button clicked.");
        }
    }
}