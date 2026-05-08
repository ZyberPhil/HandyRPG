using UnityEngine;
using System;

namespace HandyRPG.Combat
{
    /// <summary>
    /// HP-Management für Spieler und Gegner.
    /// Nutzt Events für UI-Updates und Damage-Feedback.
    /// </summary>
    public class HealthComponent : MonoBehaviour
    {
        [Header("Config")]
        public int maxHealth = 100;

        private int currentHealth;

        public int CurrentHealth => currentHealth;
        public bool IsDead => currentHealth <= 0;

        public event Action<int, int> OnHealthChanged;   // (current, max)
        public event Action<int, bool> OnDamageTaken;    // (amount, isCrit)
        public event Action OnDeath;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        public void Initialize(int hp)
        {
            maxHealth = hp;
            currentHealth = hp;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void TakeDamage(int amount, bool isCrit = false)
        {
            if (IsDead) return;
            amount = Mathf.Max(1, amount);
            currentHealth = Mathf.Max(0, currentHealth - amount);
            OnDamageTaken?.Invoke(amount, isCrit);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0)
            {
                currentHealth = 0;
                OnDeath?.Invoke();
            }
        }

        public void Heal(int amount)
        {
            if (IsDead) return;
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}
