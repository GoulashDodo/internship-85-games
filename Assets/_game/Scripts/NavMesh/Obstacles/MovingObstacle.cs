using UnityEngine;

namespace _game.Scripts.NavMesh.Obstacles
{
    public class MovingObstacle : MonoBehaviour
    {
        [SerializeField] private Transform _pointA;
        [SerializeField] private Transform _pointB;
        [SerializeField] private float _moveSpeed = 2f;

        private Transform _currentTarget;

        private void Start()
        {
            transform.position = _pointA.position;
            _currentTarget = _pointB;
        }

        private void Update()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _currentTarget.position,
                _moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, _currentTarget.position) > 0.05f)
            {
                return;
            }

            _currentTarget = _currentTarget == _pointA ? _pointB : _pointA;
        }
    }
}