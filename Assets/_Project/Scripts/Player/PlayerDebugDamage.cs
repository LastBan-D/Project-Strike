using ProjectStrike.Combat;
using ProjectStrike.GameMode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectStrike.Player
{
    public class PlayerDebugDamage : MonoBehaviour
    {
        [SerializeField] private Key damageKey = Key.K;
        [SerializeField] private int damage = 25;

        private HealthComponent health;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
        }

        private void Update()
        {
            if (health == null || Keyboard.current == null)
            {
                return;
            }

            if (RoundManager.Instance != null && !RoundManager.Instance.CanAct)
            {
                return;
            }

            if (Keyboard.current[damageKey].wasPressedThisFrame)
            {
                health.TakeDamage(damage);
                Debug.Log($"[Debug] Self damage {damage}, HP {health.Current}/{health.Max}");
            }
        }
    }
}
