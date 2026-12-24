using Slap.Combat;
using Slap.Player;
using UnityEngine;

namespace Slap.Animation
{
    /// <summary>
    /// Drives the imported Hazmat character Animator from player/dummy state.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Health health;
        [SerializeField] private bool isDummy;

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();

            if (health != null)
            {
                health.Damaged += HandleDamaged;
                health.Died += HandleDied;
                health.Respawned += HandleRespawned;
            }
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.Damaged -= HandleDamaged;
                health.Died -= HandleDied;
                health.Respawned -= HandleRespawned;
            }
        }

        private void Update()
        {
            if (_animator == null) return;

            if (isDummy)
            {
                _animator.SetFloat("Speed", 0f);
                return;
            }

            float speed = motor != null ? motor.PlanarVelocity.magnitude : 0f;
            _animator.SetFloat("Speed", speed);
            _animator.SetBool("Grounded", motor == null || motor.IsGrounded);
            _animator.SetBool("Crouching", motor != null && motor.IsCrouching);
            _animator.SetBool("Aiming", input != null && input.AimHeld);
        }

        private void HandleDamaged(float amount)
        {
            if (_animator != null) _animator.SetTrigger("Hit");
        }

        private void HandleDied()
        {
            if (_animator != null) _animator.SetBool("Dead", true);
        }

        private void HandleRespawned()
        {
            if (_animator != null) _animator.SetBool("Dead", false);
        }
    }
}
