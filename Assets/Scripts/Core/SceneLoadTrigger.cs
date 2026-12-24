using UnityEngine;
using UnityEngine.Events;

namespace Slap.Core
{
    /// <summary>
    /// Trigger that invokes UnityEvent when player enters (for level end, checkpoints, etc.).
    /// Can be wired in Inspector without code.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SceneLoadTrigger : MonoBehaviour
    {
        [SerializeField] private string requiredTag = "Player";
        [SerializeField] private bool triggerOnce = true;
        [SerializeField] private UnityEvent onPlayerEnter;

        private bool _triggered;

        private void Reset()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_triggered && triggerOnce)
            {
                return;
            }

            if (!string.IsNullOrEmpty(requiredTag) && !other.CompareTag(requiredTag))
            {
                return;
            }

            _triggered = true;
            onPlayerEnter?.Invoke();
        }

        // UnityEvent-friendly
        public void ResetTrigger()
        {
            _triggered = false;
        }
    }
}
