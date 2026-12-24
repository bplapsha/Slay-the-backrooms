using UnityEngine;

namespace Slap.Player
{
    /// <summary>
    /// Simple CharacterController movement with Fortnite-like camera-relative controls.
    /// Keyboard/mouse only: WASD move, Shift sprint, Ctrl crouch, Space jump.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraTransform;

        [Header("Move")]
        [SerializeField] private float walkSpeed = 4.5f;
        [SerializeField] private float sprintSpeed = 7.5f;
        [SerializeField] private float crouchSpeed = 2.5f;
        [SerializeField] private float rotationSpeed = 12f;

        [Header("Jump / Gravity")]
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundedStickForce = -2f;

        [Header("Crouch")]
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.1f;
        [SerializeField] private float crouchTransitionSpeed = 12f;

        private CharacterController _controller;
        private PlayerInputReader _input;
        private float _verticalVelocity;
        private float _standingCenterY;
        private float _crouchCenterY;

        public bool IsGrounded => _controller.isGrounded;
        public bool IsCrouching { get; private set; }
        public bool IsSprinting { get; private set; }
        public Vector3 PlanarVelocity { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<PlayerInputReader>();

            standingHeight = _controller.height;
            _standingCenterY = _controller.center.y;
        }

        private void Update()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            UpdateCrouchState();
            MoveCharacter();
        }

        private void UpdateCrouchState()
        {
            bool wantsCrouch = _input.CrouchHeld;
            if (!wantsCrouch && IsCrouching && !CanStandUp())
            {
                wantsCrouch = true;
            }

            IsCrouching = wantsCrouch;

            float targetHeight = IsCrouching ? crouchHeight : standingHeight;
            float targetCenterY = IsCrouching ? crouchHeight * 0.5f : _standingCenterY;

            _controller.height = Mathf.Lerp(_controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
            Vector3 center = _controller.center;
            center.y = Mathf.Lerp(center.y, targetCenterY, crouchTransitionSpeed * Time.deltaTime);
            _controller.center = center;
        }

        private bool CanStandUp()
        {
            // MVP: skip ceiling check to keep setup simple.
            return true;
        }

        private void MoveCharacter()
        {
            Vector2 moveInput = _input.Move;
            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            Vector3 cameraForward = Vector3.forward;
            Vector3 cameraRight = Vector3.right;
            if (cameraTransform != null)
            {
                cameraForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
                cameraRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            }

            Vector3 moveDirection = cameraRight * moveInput.x + cameraForward * moveInput.y;
            if (moveDirection.sqrMagnitude > 1f)
            {
                moveDirection.Normalize();
            }

            bool wantsSprint = _input.SprintHeld && !_input.CrouchHeld && !_input.AimHeld && moveInput.y > 0.1f;
            IsSprinting = wantsSprint;

            float speed = walkSpeed;
            if (IsCrouching)
            {
                speed = crouchSpeed;
            }
            else if (wantsSprint)
            {
                speed = sprintSpeed;
            }

            PlanarVelocity = moveDirection * speed;

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = groundedStickForce;
            }

            if (_input.JumpPressed)
            {
                _input.ConsumeJump();
                if (_controller.isGrounded && !IsCrouching)
                {
                    _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                }
            }

            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = PlanarVelocity + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            UpdateRotation(moveDirection);
        }

        private void UpdateRotation(Vector3 moveDirection)
        {
            Vector3 lookDirection = moveDirection;

            if (_input.AimHeld && cameraTransform != null)
            {
                lookDirection = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            }

            if (lookDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        public void SetCameraTransform(Transform target)
        {
            cameraTransform = target;
        }
    }
}
