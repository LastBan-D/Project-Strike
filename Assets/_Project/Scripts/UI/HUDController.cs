using System.Collections;
using ProjectStrike.Combat;
using ProjectStrike.Core;
using ProjectStrike.GameMode;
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
        [SerializeField] private Text roundText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text bombText;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text resultText;
        [SerializeField] private Button nextRoundButton;

        private HealthComponent health;
        private WeaponController weapon;
        private Bomb bomb;
        private bool resultVisible;
        private string crosshairDefault;
        private Coroutine hitFlash;

        private void OnEnable()
        {
            Bind();
        }

        private void Start()
        {
            Bind();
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
            bomb = FindFirstObjectByType<Bomb>();

            if (health != null)
            {
                health.Changed += OnHealthChanged;
            }

            if (weapon != null)
            {
                weapon.AmmoChanged += OnWeaponChanged;
                weapon.HitConfirmed += OnHitConfirmed;
            }

            if (crosshairText != null)
            {
                crosshairText.enabled = true;
                if (string.IsNullOrEmpty(crosshairDefault))
                {
                    crosshairDefault = crosshairText.text;
                }
            }

            if (teamText != null && playerTeam != null)
            {
                teamText.text = playerTeam.Team.ToString().ToUpperInvariant();
            }

            if (nextRoundButton != null)
            {
                nextRoundButton.onClick.RemoveListener(OnNextRoundClicked);
                nextRoundButton.onClick.AddListener(OnNextRoundClicked);
            }

            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }

            resultVisible = false;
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
                weapon.HitConfirmed -= OnHitConfirmed;
            }

            if (hitFlash != null)
            {
                StopCoroutine(hitFlash);
                hitFlash = null;

                if (crosshairText != null)
                {
                    crosshairText.text = string.IsNullOrEmpty(crosshairDefault) ? "+" : crosshairDefault;
                }
            }

            if (nextRoundButton != null)
            {
                nextRoundButton.onClick.RemoveListener(OnNextRoundClicked);
            }
        }

        private void Update()
        {
            RefreshRoundHud();
            RefreshResultPanel();
        }

        private void OnHitConfirmed(bool damageable)
        {
            if (crosshairText == null)
            {
                return;
            }

            if (hitFlash != null)
            {
                StopCoroutine(hitFlash);
            }

            hitFlash = StartCoroutine(HitFlashRoutine(damageable));
        }

        private IEnumerator HitFlashRoutine(bool damageable)
        {
            crosshairText.text = "X";
            crosshairText.color = damageable
                ? new Color(1f, 0.22f, 0.16f)
                : Color.white;

            yield return new WaitForSeconds(0.08f);

            crosshairText.text = string.IsNullOrEmpty(crosshairDefault) ? "+" : crosshairDefault;
            RefreshWeapon();
            hitFlash = null;
        }

        private void OnHealthChanged(int current, int max)
        {
            RefreshHealth();
        }

        private void OnWeaponChanged()
        {
            RefreshWeapon();
        }

        private void OnNextRoundClicked()
        {
            if (RoundManager.Instance != null)
            {
                RoundManager.Instance.RestartNow();
            }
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

        private void RefreshRoundHud()
        {
            RoundManager roundManager = RoundManager.Instance;

            if (roundText != null)
            {
                string text = string.Empty;

                if (roundManager != null)
                {
                    switch (roundManager.State)
                    {
                        case RoundState.FreezeTime:
                            text = $"FREEZE {Mathf.CeilToInt(roundManager.Remaining)}";
                            break;
                        case RoundState.Playing:
                            text = $"ROUND {Mathf.CeilToInt(roundManager.Remaining)}";
                            break;
                        case RoundState.BombPlanted:
                            text = bomb != null
                                ? $"BOMB {Mathf.CeilToInt(bomb.Remaining)}"
                                : "BOMB PLANTED";
                            break;
                        case RoundState.RoundOver:
                            text = "ROUND OVER";
                            break;
                    }
                }

                roundText.text = text;
            }

            if (scoreText != null)
            {
                scoreText.text = $"ATTACKERS {MatchScore.AttackersWins}  :  {MatchScore.DefendersWins} DEFENDERS";
            }

            if (bombText != null)
            {
                string text = string.Empty;

                if (bomb != null)
                {
                    switch (bomb.State)
                    {
                        case BombState.Carried:
                            text = bomb.IsCarried ? "BOMB: CARRIED" : string.Empty;
                            break;
                        case BombState.Planted:
                            text = $"BOMB: PLANTED {Mathf.CeilToInt(bomb.Remaining)}s";
                            break;
                        case BombState.Defused:
                            text = "BOMB: DEFUSED";
                            break;
                        case BombState.Exploded:
                            text = "BOMB: EXPLODED";
                            break;
                    }
                }

                bombText.text = text;
            }
        }

        private void RefreshResultPanel()
        {
            if (resultPanel == null)
            {
                return;
            }

            bool shouldShow = RoundManager.Instance != null
                && RoundManager.Instance.State == RoundState.RoundOver;

            if (shouldShow == resultVisible)
            {
                return;
            }

            resultVisible = shouldShow;
            resultPanel.SetActive(shouldShow);

            if (crosshairText != null)
            {
                crosshairText.enabled = !shouldShow;
            }

            if (shouldShow && resultText != null)
            {
                resultText.text = $"{RoundManager.Instance.Result}\n\nATTACKERS {MatchScore.AttackersWins}  :  {MatchScore.DefendersWins} DEFENDERS";
            }
        }
    }
}
