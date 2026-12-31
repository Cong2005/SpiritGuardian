using System;
using UnityEngine;

namespace Game01
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 50f;
        [SerializeField] private bool destroyOnDeath = true;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }
        public bool IsInvulnerable { get; set; }

        public event Action<float, float> OnHealthChanged;
        public event Action<float> OnDamaged;
        public event Action OnDied;

        private void Awake()
        {
            CurrentHealth = maxHealth;
            IsDead = false;
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || IsInvulnerable || amount <= 0f)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            Debug.Log($"[Health] {name} nhận {amount} sát thương -> {CurrentHealth}/{maxHealth}");

            OnDamaged?.Invoke(amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0f)
            {
                IsDead = true;
                OnDied?.Invoke();

                if (destroyOnDeath)
                {
                    Debug.Log($"[Health] {name} đã hết máu và biến mất.");
                    Destroy(gameObject);
                }
            }
        }

        [ContextMenu("Test Take 20 Damage")]
        private void TestTake20Damage()
        {
            TakeDamage(20f);
        }
    }
}
