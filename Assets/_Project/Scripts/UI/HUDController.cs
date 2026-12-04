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
        [SerializeField] private Text teamText;

        private HealthComponent health;
        private WeaponController weapon;

        private void OnEnable()
        {
            Bind();
        }

        private void Start()
        {
            if (health == null || weapon == null)
            {
                Bind();
            }
            else
            {
                RefreshHealth();
                RefreshWeapon();
            }
        }

        private void Bind()
        {
            Unbind();

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            health = player.GetComponent<HealthComponent>();
            weapon = player.GetComponent<WeaponController>();
            ProjectStrike.Player.PlayerTeam playerTeam = player.GetComponent<ProjectStrike.Player.PlayerTeam>();

            if (health != null)
            {
                health.Changed += OnHealthChanged;
            }

            if (weapon != null)
            {
                weapon.AmmoChanged += OnWeaponChanged;
            }

            if (teamText != null && playerTeam != null)
            {
                teamText.text = playerTeam.Team.ToString().ToUpperInvariant();
            }

            RefreshHealth();
            RefreshWeapon();
        }

        private void OnDisable()
        {
            Unbind();
        }

        private void Unbind()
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
