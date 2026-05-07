using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerFirstPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _cameraTransform;

        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _gravity = -20f;

        [Header("Look")]
        [SerializeField] private float _mouseSensitivity = 0.15f;
        [SerializeField] private float _minVerticalAngle = -80f;
        [SerializeField] private float _maxVerticalAngle = 80f;

        private GameInput _inputActions;
        private CharacterController _characterController;

        private Vector2 _moveInput;
        private Vector2 _lookInput;

        private float _cameraPitch;
        private float _verticalSpeed;

        private void Awake()
        {
            _inputActions = new GameInput();
            _characterController = GetComponent<CharacterController>();
        }

        private void Start()
        {
            LockCursor();
        }

        private void OnEnable()
        {
            _inputActions.Gameplay.Enable();

            _inputActions.Gameplay.Move.performed += OnMovePerformed;
            _inputActions.Gameplay.Move.canceled += OnMoveCanceled;

            _inputActions.Gameplay.Look.performed += OnLookPerformed;
            _inputActions.Gameplay.Look.canceled += OnLookCanceled;

            _inputActions.Gameplay.Fire.performed += OnFirePerformed;
        }

        private void OnDisable()
        {
            _inputActions.Gameplay.Move.performed -= OnMovePerformed;
            _inputActions.Gameplay.Move.canceled -= OnMoveCanceled;

            _inputActions.Gameplay.Look.performed -= OnLookPerformed;
            _inputActions.Gameplay.Look.canceled -= OnLookCanceled;

            _inputActions.Gameplay.Fire.performed -= OnFirePerformed;

            _inputActions.Gameplay.Disable();
        }

        private void Update()
        {
            Move();
            Look();
        }

        private void Move()
        {
            Vector3 moveDirection = transform.right * _moveInput.x + transform.forward * _moveInput.y;

            if (_characterController.isGrounded && _verticalSpeed < 0f)
            {
                _verticalSpeed = -1f;
            }

            _verticalSpeed += _gravity * Time.deltaTime;

            Vector3 finalMovement = moveDirection * _moveSpeed;
            finalMovement.y = _verticalSpeed;

            _characterController.Move(finalMovement * Time.deltaTime);
        }

        private void Look()
        {
            float mouseX = _lookInput.x * _mouseSensitivity;
            float mouseY = _lookInput.y * _mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);

            _cameraPitch -= mouseY;
            _cameraPitch = Mathf.Clamp(_cameraPitch, _minVerticalAngle, _maxVerticalAngle);

            _cameraTransform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
        }

        private void Fire()
        {
            Debug.Log("Firing!");
        }


        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
        }

        private void OnMoveCanceled(InputAction.CallbackContext context)
        {
            _moveInput = Vector2.zero;
        }

        private void OnLookPerformed(InputAction.CallbackContext context)
        {
            _lookInput = context.ReadValue<Vector2>();
        }

        private void OnLookCanceled(InputAction.CallbackContext context)
        {
            _lookInput = Vector2.zero;
        }

        private void OnFirePerformed(InputAction.CallbackContext context)
        {
            Fire();
        }
        
        
        private void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        
    }
}