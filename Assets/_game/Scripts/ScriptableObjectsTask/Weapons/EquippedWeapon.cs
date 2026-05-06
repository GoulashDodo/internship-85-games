using _game.Scripts.ScriptableObjectsTask.Weapons.Settings;

namespace _game.Scripts.ScriptableObjectsTask.Weapons
{
    
    
    //C# class for storing runtime data, such as cooldown
    public class EquippedWeapon
    {
        public readonly WeaponSettings Settings;
        
        private float _lastAttackTime;
        
        public EquippedWeapon(WeaponSettings settings)
        {
            Settings = settings;
        }
        
        
        
        public bool CanAttack(float currentTime)
        {
            return currentTime >= _lastAttackTime + Settings.Cooldown;
        }

        public void SetLastAttackTime(float currentTime)
        {
            _lastAttackTime = currentTime;
        }
        
    }
    
}