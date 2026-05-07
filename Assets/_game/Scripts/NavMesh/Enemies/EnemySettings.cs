using UnityEngine;

namespace _game.Scripts.NavMesh.Enemies
{
    
    [CreateAssetMenu(menuName = "Game/Enemy/Enemy Settings")]
    public class EnemySettings : ScriptableObject
    {
        [field: SerializeField] public float DetectionRadius { get; private set; } = 5f;

        [field: SerializeField] public float PatrolStoppingDistance { get; private set; } = 0.5f;

        [field: SerializeField] public float WaitTime { get; private set; } = 1.5f;
    }
}