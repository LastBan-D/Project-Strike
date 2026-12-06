using ProjectStrike.Combat;
using UnityEngine;

namespace ProjectStrike.Demo
{
    public class SimpleHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int currentHealth = 100;

        public int CurrentHealth { get { return currentHealth; } }
        public bool IsAlive { get { return currentHealth > 0; } }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || currentHealth <= 0)
            {
                return;
            }

            currentHealth = Mathf.Max(0, currentHealth - amount);
            Debug.Log($"{name} took {amount} damage, health {currentHealth}/{maxHealth}");

            if (currentHealth <= 0)
            {
                Debug.Log($"{name} is destroyed");
                Destroy(gameObject);
            }
        }
    }
}
