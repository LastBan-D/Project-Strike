using System;
using ProjectStrike.Core;
using UnityEngine;

namespace ProjectStrike.Combat
{
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private bool destroyOnDeath;

        private Health health;

        public int Current { get { return health != null ? health.Current : 0; } }
        public int Max { get { return health != null ? health.Max : maxHealth; } }
        public bool IsAlive { get { return health != null && health.IsAlive; } }

        public event Action<int, int> Changed;
        public event Action Died;

        private void Awake()
        {
            health = new Health(maxHealth);
            health.Changed += OnHealthChanged;
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive)
            {
                return;
            }

            health.TakeDamage(amount);

            if (!health.IsAlive)
            {
                if (Died != null)
                {
                    Died();
                }

                if (destroyOnDeath)
                {
                    Destroy(gameObject);
                }
            }
        }

        public void Heal(int amount)
        {
            health.Heal(amount);
        }

        public void ResetHealth()
        {
            health.Reset();
        }

        private void OnHealthChanged(int current, int max)
        {
            if (Changed != null)
            {
                Changed(current, max);
            }
        }
    }
}
