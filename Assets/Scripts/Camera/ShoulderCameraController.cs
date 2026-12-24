using Slap.Player;
using UnityEngine;

namespace Slap.CameraSystem
{
    /// <summary>
    /// Simple over-the-shoulder camera (keyboard/mouse only).
    /// Hold RMB (Aim) for tighter FOV/shoulder view.
    /// </summary>
    public class ShoulderCameraController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform target;
        [SerializeField] private PlayerInputReader inputReader;

        [Header("Position")]
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.45f, 0.1f, 0f);
        [SerializeField] private float distance = 3.2f;
        [SerializeField] private float minPitch = -35f;
        [SerializeField] private float maxPitch = 70f;

        [Header("Mouse Look")]
        [SerializeField] private float mouseSensitivity = 0.12f;
        [SerializeField] private bool invertY;

        [Header("Smoothing")]
        [SerializeField] private float positionSmoothTime = 0.06f;
        [SerializeField] private float rotationSmoothSpeed = 25f;

        [Header("Aim (RMB)")]
        [SerializeField] private float normalFov = 60f;
        [SerializeField] private float aimFov = 45f;
        [SerializeField] private float aimDistance = 2.2f;
        [SerializeField] private Vector3 aimShoulderOffset = new Vector3(0.55f, 0.12f, 0f);
        [SerializeField] private float aimLerpSpeed = 12f;

        [Header("Collision")]
        [SerializeField] private float collisionRadius = 0.2f;
        [SerializeField] private float collisionBuffer = 0.15f;
        [SerializeField] private LayerMask collisionMask = ~0;

        [Header("Cursor")]
        [SerializeField] private bool manageCursor = true;

        private float _yaw;
        private float _pitch = 10f;
        private Vector3 _positionVelocity;
        private Camera _camera;
        private float _currentDistance;
        private Vector3 _currentShoulderOffset;
        private float _currentFov;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _currentDistance = distance;
            _currentShoulderOffset = shoulderOffset;
            _currentFov = normalFov;

            Vector3 angles = transform.eulerAngles;
            _yaw = angles.y;
            _pitch = angles.x;

            if (target != null)
            {
                _yaw = target.eulerAngles.y;
            }
        }

        private void OnEnable()
        {
            if (manageCursor)
            {
                LockCursor();
            }
        }

        private void OnDisable()
        {
            if (manageCursor)
            {
                UnlockCursor();
            }
        }

        // UnityEvent-friendly
        public void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // UnityEvent-friendly
        public void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void LateUpdate()
        {
            if (target == null || inputReader == null)
            {
                return;
            }

            UpdateAimState();

            Vector2 look = inputReader.Look;
            float yInput = invertY ? look.y : -look.y;
            _yaw += look.x * mouseSensitivity;
            _pitch += yInput * mouseSensitivity;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSmoothSpeed * Time.deltaTime);

            Vector3 desiredOffset = rotation * _currentShoulderOffset;
            Vector3 desiredPosition = target.position + desiredOffset - rotation * Vector3.forward * _currentDistance;
            desiredPosition = ApplyCollision(target.position + desiredOffset, desiredPosition);

            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _positionVelocity, positionSmoothTime);
        }

        private void UpdateAimState()
        {
            bool aiming = inputReader.AimHeld;

            float targetFov = aiming ? aimFov : normalFov;
            float targetDistance = aiming ? aimDistance : distance;
            Vector3 targetOffset = aiming ? aimShoulderOffset : shoulderOffset;

            _currentFov = Mathf.Lerp(_currentFov, targetFov, aimLerpSpeed * Time.deltaTime);
            _currentDistance = Mathf.Lerp(_currentDistance, targetDistance, aimLerpSpeed * Time.deltaTime);
            _currentShoulderOffset = Vector3.Lerp(_currentShoulderOffset, targetOffset, aimLerpSpeed * Time.deltaTime);

            if (_camera != null)
            {
                _camera.fieldOfView = _currentFov;
            }
        }

        private Vector3 ApplyCollision(Vector3 pivot, Vector3 desiredPosition)
        {
            Vector3 direction = desiredPosition - pivot;
            float targetDistance = direction.magnitude;
            if (targetDistance <= 0.001f)
            {
                return desiredPosition;
            }

            direction /= targetDistance;
            RaycastHit[] hits = Physics.SphereCastAll(pivot, collisionRadius, direction, targetDistance, collisionMask, QueryTriggerInteraction.Ignore);
            if (hits.Length == 0)
            {
                return desiredPosition;
            }

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            for (int i = 0; i < hits.Length; i++)
            {
                Collider hitCollider = hits[i].collider;
                if (hitCollider == null)
                {
                    continue;
                }

                if (target != null && hitCollider.transform.IsChildOf(target.root))
                {
                    continue;
                }

                float safeDistance = Mathf.Max(0.1f, hits[i].distance - collisionBuffer);
                return pivot + direction * safeDistance;
            }

            return desiredPosition;
        }

        public float Yaw => _yaw;
    }
}
