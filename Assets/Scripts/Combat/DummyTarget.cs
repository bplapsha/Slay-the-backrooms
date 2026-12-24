using System.Collections;
using UnityEngine;

namespace Slap.Combat
{
    /// <summary>
    /// Simple mannequin/target: takes damage, "dies", then respawns at its start position.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class DummyTarget : MonoBehaviour
    {
        [SerializeField] private float respawnDelay = 2f;
        [SerializeField] private Renderer[] renderers;
        [SerializeField] private Collider[] colliders;

        private Health _health;
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private Coroutine _respawnRoutine;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _startPosition = transform.position;
            _startRotation = transform.rotation;
            CacheParts();
        }

        private void OnEnable()
        {
            if (_health == null) _health = GetComponent<Health>();
            _health.Died += HandleDeath;
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.Died -= HandleDeath;
            }
        }

        // UnityEvent-friendly (can also be hooked to Health.onDied in Inspector)
        public void HandleDeath()
        {
            if (_respawnRoutine != null)
            {
                StopCoroutine(_respawnRoutine);
            }

            _respawnRoutine = StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            SetAliveVisual(false);
            yield return new WaitForSeconds(respawnDelay);

            transform.position = _startPosition;
            transform.rotation = _startRotation;
            _health.ResetHealth();
            SetAliveVisual(true);
            _respawnRoutine = null;
        }

        private void CacheParts()
        {
            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<Renderer>(true);
            }

            if (colliders == null || colliders.Length == 0)
            {
                colliders = GetComponentsInChildren<Collider>(true);
            }
        }

        private void SetAliveVisual(bool alive)
        {
            foreach (Renderer r in renderers)
            {
                if (r != null)
                {
                    r.enabled = alive;
                }
            }

            foreach (Collider c in colliders)
            {
                if (c != null)
                {
                    c.enabled = alive;
                }
            }
        }

        // UnityEvent-friendly
        public void SetRespawnPoint(Transform point)
        {
            if (point == null) return;
            _startPosition = point.position;
            _startRotation = point.rotation;
        }
    }
}

