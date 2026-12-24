using Slap.Player;
using UnityEngine;

namespace Slap.Combat
{
    /// <summary>
    /// Simple keyboard/mouse raycast weapon (LMB to shoot).
    /// Uses camera center as aim point (Fortnite-style crosshair shooting).
    /// </summary>
    public class RaycastWeapon : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform muzzle;

        [Header("Weapon")]
        [SerializeField] private float damage = 50f;
        [SerializeField] private float range = 80f;
        [SerializeField] private float fireCooldown = 0.35f;
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Debug")]
        [SerializeField] private bool drawDebugLine = true;
        [SerializeField] private float debugLineDuration = 0.15f;

        private float _nextFireTime;

        private void Awake()
        {
            if (aimCamera == null)
            {
                aimCamera = Camera.main;
            }
        }

        private void Update()
        {
            if (inputReader == null)
            {
                return;
            }

            if (aimCamera == null)
            {
                aimCamera = Camera.main;
                if (aimCamera == null)
                {
                    return;
                }
            }

            if (inputReader.AttackPressed)
            {
                inputReader.ConsumeAttack();
                TryShoot();
            }
        }

        // UnityEvent-friendly
        public void TryShoot()
        {
            if (Time.time < _nextFireTime)
            {
                return;
            }

            _nextFireTime = Time.time + fireCooldown;

            Ray ray = GetAimRay();
            if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                if (drawDebugLine)
                {
                    Debug.DrawLine(ray.origin, hit.point, Color.yellow, debugLineDuration);
                }

                Health health = hit.collider.GetComponentInParent<Health>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                }
            }
            else if (drawDebugLine)
            {
                Debug.DrawLine(ray.origin, ray.origin + ray.direction * range, Color.red, debugLineDuration);
            }
        }

        private Ray GetAimRay()
        {
            // Aim from screen center for consistent shoulder-camera shooting.
            return aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        }
    }
}
