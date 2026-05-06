using UnityEngine;

namespace _game.Scripts.ScriptableObjectsTask.Weapons.Settings
{
    
    [CreateAssetMenu(fileName = "WeaponSettings", menuName = "Game/Weapon/Weapon Settings")]
    public class WeaponSettings : ScriptableObject
    {

        [field: SerializeField] public WeaponType WeaponType { get; private set; }
        
        [field: Header("Description")]
        [field: SerializeField] public string ItemName { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        

        
        [field: Header("Gameplay")]
        [field: SerializeField] public int Damage { get; private set; }
        [field: SerializeField] public int Range { get; private set; }
        [field: SerializeField] public float Cooldown { get; private set; }

        
    }
}
