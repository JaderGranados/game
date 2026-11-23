using System;
using TopDown.Core;
using UnityEngine;

namespace TopDown.Combat
{
    /// <summary>
    /// Class to manage the health of the components
    /// </summary>
    public sealed class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1), Tooltip("The maximum health of an objective. E.g. 320")]
        private int maxHealth = 1;
        private Health health;
        /// <summary>
        /// Event raised when the health of an object changes
        /// </summary>
        public event Action<int, int> HealthChanged;
        /// <summary>
        /// Event raised when the object is "dead"
        /// </summary>
        public event Action Died;
        /// <inheritdoc/>
        public void TakeDamage(int amount)
        {
            if (health.IsDead)
                return;
            health.TakeDamage(amount);
            HealthChanged?.Invoke(health.Current, health.MaxHealth);
            if (health.IsDead)
            {
                Died?.Invoke();
            }
        }

        #region Unity Methods
        private void Awake()
        {
            health = new(maxHealth);
        }
        #endregion
    }
}
