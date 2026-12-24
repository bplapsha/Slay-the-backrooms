using System;
using UnityEngine;
using UnityEngine.Events;

namespace Slap.Combat
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnDeath;

        [Header("Events")]
        [SerializeField] private UnityEvent<float> onDamaged;
        [SerializeField] private UnityEvent onDied;
        [SerializeField] private UnityEvent onRespawned;

        public event Action<float> Damaged;
        public event Action Died;
        public event Action Respawned;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        // UnityEvent-friendly
        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            onDamaged?.Invoke(amount);
            Damaged?.Invoke(amount);

            if (CurrentHealth <= 0f)
            {
                Die();
            }
        }

        // UnityEvent-friendly
        public void Kill()
        {
            if (IsDead)
            {
                return;
            }

            CurrentHealth = 0f;
            Die();
        }

        // UnityEvent-friendly
        public void ResetHealth()
        {
            IsDead = false;
            CurrentHealth = maxHealth;
            onRespawned?.Invoke();
            Respawned?.Invoke();
        }

        public void SetMaxHealth(float value)
        {
            maxHealth = Mathf.Max(1f, value);
            CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);
        }

        private void Die()
        {
            if (IsDead)
            {
                return;
            }

            IsDead = true;
            onDied?.Invoke();
            Died?.Invoke();

            if (destroyOnDeath)
            {
                Destroy(gameObject);
            }
        }
    }
}
