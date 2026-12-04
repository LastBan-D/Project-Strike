using ProjectStrike.Combat;
using ProjectStrike.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectStrike.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Text healthText;
        [SerializeField] private Text ammoText;
        [SerializeField] private Text stateText;
        [SerializeField] private Text crosshairText;

        private HealthComponent health;
        private WeaponController weapon;

        private void OnEnable()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            health = player.GetComponent<HealthComponent>();
            weapon = player.GetComponent<WeaponController>();

            if (health != null)
            {
                health.Changed += OnHealthChanged;
            }

            if (weapon != null)
            {
                weapon.AmmoChanged += OnWeaponChanged;
            }

            RefreshHealth();
            RefreshWeapon();
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.Changed -= OnHealthChanged;
            }

            if (weapon != null)
            {
                weapon.AmmoChanged -= OnWeaponChanged;
            }
        }

        private void OnHealthChanged(int current, int max)
        {
            RefreshHealth();
        }

        private void OnWeaponChanged()
        {
            RefreshWeapon();
        }

        private void RefreshHealth()
        {
            if (healthText != null && health != null)
            {
                healthText.text = $"HP {health.Current}/{health.Max}";
            }
        }

        private void RefreshWeapon()
        {
            if (weapon == null)
            {
                return;
            }

            if (ammoText != null)
            {
                ammoText.text = $"{weapon.Ammo} / {weapon.Reserve}";
            }

            if (stateText != null)
            {
                stateText.text = weapon.State.ToString();
            }

            if (crosshairText != null)
            {
                crosshairText.color = weapon.State == WeaponState.Empty
                    ? new Color(1f, 0.3f, 0.2f)
                    : Color.white;
            }
        }
    }
}
