using _game.Scripts.ScriptableObjectsTask.Weapons.Settings;
using UnityEngine;

namespace _game.Scripts.ScriptableObjectsTask.Weapons
{
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private WeaponSettings _initialWeaponSettings;

        private EquippedWeapon _equippedWeapon;

        private void Awake()
        {
            _equippedWeapon = new EquippedWeapon(_initialWeaponSettings);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                TryAttack();
            }

        }

        private void TryAttack()
        {
            if (!_equippedWeapon.CanAttack(Time.time))
            {
                Debug.Log("Weapon on a cooldown!");
                return;
            }
            
            Attack();
            _equippedWeapon.SetLastAttackTime(Time.time);
        }

        private void Attack()
        {
            Debug.Log($"Attacking with: {_equippedWeapon.Settings.ItemName} " +
                      $"Dealing damage: {_equippedWeapon.Settings.Damage} " +
                      $"Range: {_equippedWeapon.Settings.Range}"
                      );
        }
        
        public void SetWeapon(WeaponSettings settings)
        {
            _equippedWeapon = new EquippedWeapon(settings);
            Debug.Log($"Weapon Set: {_equippedWeapon.Settings.ItemName}");

        }
        
    }
}