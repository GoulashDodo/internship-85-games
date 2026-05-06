using _game.Scripts.ScriptableObjectsTask.Weapons;
using _game.Scripts.ScriptableObjectsTask.Weapons.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace _game.Scripts.ScriptableObjectsTask.UI
{
    
    [RequireComponent(typeof(Button))]
    public class UIButtonSetWeapon : MonoBehaviour
    {
        [SerializeField] private WeaponSettings _settings;
        [SerializeField] private WeaponController _controller;
    
        
        private Button _button;
        
        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnButtonClick);
        }
        
        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnButtonClick);
        }


        private void OnButtonClick()
        {
            _controller.SetWeapon(_settings);   
        }
        
    }
}