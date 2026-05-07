using UnityEngine;
using UnityEngine.AI;

namespace _game.Scripts.NavMesh.Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class EnemyAiPatrol : MonoBehaviour
    {


        [Header("References")]
        [SerializeField] private Transform _player;
        [SerializeField] private Transform[] _patrolPoints;

        [Header("Detection")]
        [SerializeField] private EnemySettings _settings;
        
        

        private NavMeshAgent _agent;
        private EnemyAiState _currentState = EnemyAiState.Patrol;

        private int _currentPatrolIndex;
        private float _waitTimer;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            SetNextPatrolDestination();
        }

        private void Update()
        {
            _currentState = IsPlayerInDetectionRadius()
                ? EnemyAiState.Chase
                : EnemyAiState.Patrol;

            switch (_currentState)
            {
                case EnemyAiState.Patrol:
                    UpdatePatrol();
                    break;

                case EnemyAiState.Chase:
                    UpdateChase();
                    break;
            }
        }

        private void UpdatePatrol()
        {
            if (_patrolPoints == null || _patrolPoints.Length == 0)
            {
                return;
            }

            if (HasReachedDestination(_settings.PatrolStoppingDistance) == false)
            {
                return;
            }

            _agent.isStopped = true;
            _waitTimer += Time.deltaTime;

            if (_waitTimer < _settings.WaitTime)
            {
                return;
            }

            _waitTimer = 0f;
            _agent.isStopped = false;

            _currentPatrolIndex++;
            _currentPatrolIndex %= _patrolPoints.Length;

            SetNextPatrolDestination();
        }

        private void UpdateChase()
        {
            _waitTimer = 0f;
            _agent.isStopped = false;

            _agent.SetDestination(_player.position);
        }

        private void SetNextPatrolDestination()
        {
            if (_patrolPoints == null || _patrolPoints.Length == 0)
            {
                return;
            }

            _agent.SetDestination(_patrolPoints[_currentPatrolIndex].position);
        }

        private bool IsPlayerInDetectionRadius()
        {
            if (_player == null)
            {
                return false;
            }

            Vector3 directionToPlayer = _player.position - transform.position;
            directionToPlayer.y = 0f;

            return directionToPlayer.sqrMagnitude <= _settings.DetectionRadius * _settings.DetectionRadius;
        }

        private bool HasReachedDestination(float stoppingDistance)
        {
            if (_agent.pathPending)
            {
                return false;
            }

            return _agent.remainingDistance <= stoppingDistance;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _settings.DetectionRadius);
        }
    }
}