using UnityEngine;
using UnityEngine.AI;

namespace _game.Scripts.NavMesh
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class PlayerClickMovement : MonoBehaviour
    {
        [Header("Raycast")]
        [SerializeField] private Camera _camera;
        [SerializeField] private LayerMask _groundMask;

        private NavMeshAgent _agent;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();

            if (_camera == null)
            {
                _camera = Camera.main;
            }
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0) == false)
            {
                return;
            }

            MoveToMousePosition();
        }

        private void MoveToMousePosition()
        {
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _groundMask) == false)
            {
                return;
            }

            _agent.isStopped = false;
            _agent.SetDestination(hit.point);
        }
    }
}