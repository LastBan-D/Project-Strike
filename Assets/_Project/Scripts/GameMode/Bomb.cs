using System.Collections.Generic;
using ProjectStrike.Combat;
using ProjectStrike.Core;
using ProjectStrike.Player;
using UnityEngine;

namespace ProjectStrike.GameMode
{
    public enum BombState
    {
        Carried,
        Planted,
        Defused,
        Exploded
    }

    public class Bomb : MonoBehaviour
    {
        [SerializeField] private BombSite site;
        [SerializeField] private float plantDuration = 3f;
        [SerializeField] private float bombTimer = 40f;
        [SerializeField] private float defuseDuration = 5f;
        [SerializeField] private bool allowPlayerDefuse = true;
        [SerializeField] private float explosionRadius = 6f;
        [SerializeField] private int explosionDamage = 100;

        private PlayerInputHandler playerInput;
        private HealthComponent playerHealth;
        private RoundManager roundManager;
        private Team playerTeam = Team.None;
        private Team planterTeam = Team.None;
        private Renderer[] renderers;
        private Collider[] colliders;
        private BombState state = BombState.Carried;
        private bool carried;
        private float plantProgress;
        private float defuseProgress;
        private float remaining;

        public BombState State { get { return state; } }
        public bool IsPlanted { get { return state == BombState.Planted; } }
        public float Remaining { get { return remaining; } }
        public float PlantProgress { get { return Mathf.Clamp01(plantProgress / plantDuration); } }
        public float DefuseProgress { get { return Mathf.Clamp01(defuseProgress / defuseDuration); } }
        public bool IsCarried { get { return carried; } }

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
            colliders = GetComponentsInChildren<Collider>();
            roundManager = RoundManager.Instance != null
                ? RoundManager.Instance
                : FindFirstObjectByType<RoundManager>();
        }

        private void Start()
        {
            SetVisible(true);
            carried = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!carried && state == BombState.Carried && other.CompareTag("Player"))
            {
                PickUp(other.gameObject);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (!carried && state == BombState.Carried && other.CompareTag("Player"))
            {
                PickUp(other.gameObject);
            }
        }

        public void PickUp(GameObject player)
        {
            if (carried || state != BombState.Carried)
            {
                return;
            }

            if (roundManager != null
                && roundManager.State != RoundState.Playing
                && roundManager.State != RoundState.FreezeTime)
            {
                return;
            }

            carried = true;
            playerInput = player.GetComponentInParent<PlayerInputHandler>();
            playerHealth = player.GetComponentInParent<HealthComponent>();
            PlayerTeam teamComponent = player.GetComponentInParent<PlayerTeam>();
            playerTeam = teamComponent != null ? teamComponent.Team : Team.None;
            planterTeam = playerTeam;
            SetVisible(false);
            Debug.Log("[Bomb] Picked up");
        }

        private bool CanPlayerDefuse()
        {
            return playerTeam != Team.None
                && planterTeam != Team.None
                && playerTeam != planterTeam;
        }

        private void Update()
        {
            if (state == BombState.Planted)
            {
                remaining -= Time.deltaTime;

                bool defusing = allowPlayerDefuse
                    && playerInput != null
                    && (playerHealth == null || playerHealth.IsAlive)
                    && site != null
                    && site.ContainsPlayer
                    && playerInput.PlantHeld
                    && CanPlayerDefuse()
                    && Cursor.lockState == CursorLockMode.Locked;

                if (defusing)
                {
                    defuseProgress += Time.deltaTime;
                    if (defuseProgress >= defuseDuration)
                    {
                        Defuse();
                        return;
                    }
                }
                else
                {
                    defuseProgress = 0f;
                }

                if (remaining <= 0f)
                {
                    Explode();
                }
                return;
            }

            if (!carried || state != BombState.Carried || playerInput == null)
            {
                return;
            }

            if (roundManager != null && roundManager.State != RoundState.Playing)
            {
                plantProgress = 0f;
                return;
            }

            bool inSite = site != null && site.ContainsPlayer;
            bool canPlant = (playerHealth == null || playerHealth.IsAlive)
                && Cursor.lockState == CursorLockMode.Locked;

            if (inSite && canPlant && playerInput.PlantHeld)
            {
                plantProgress += Time.deltaTime;
                if (plantProgress >= plantDuration)
                {
                    Plant();
                }
            }
            else
            {
                plantProgress = 0f;
            }
        }

        private void Plant()
        {
            if (state != BombState.Carried || site == null)
            {
                return;
            }

            if (roundManager != null && roundManager.State != RoundState.Playing)
            {
                plantProgress = 0f;
                return;
            }

            state = BombState.Planted;
            carried = false;
            plantProgress = 0f;
            defuseProgress = 0f;
            remaining = bombTimer;
            transform.position = site.transform.position + Vector3.up * 0.35f;
            SetVisible(true);
            Debug.Log("[Bomb] Planted");

            if (roundManager != null)
            {
                roundManager.OnBombPlanted();
            }
        }

        public void Defuse()
        {
            if (state != BombState.Planted)
            {
                return;
            }

            state = BombState.Defused;
            SetVisible(false);
            Debug.Log("[Bomb] Defused");

            if (roundManager != null)
            {
                roundManager.OnBombDefused();
            }
        }

        private void Explode()
        {
            if (state != BombState.Planted)
            {
                return;
            }

            state = BombState.Exploded;
            SetVisible(false);
            ApplyExplosionDamage();
            Debug.Log("[Bomb] Exploded");

            if (roundManager != null)
            {
                roundManager.OnBombExploded();
            }
        }

        private void ApplyExplosionDamage()
        {
            if (explosionRadius <= 0f || explosionDamage <= 0)
            {
                return;
            }

            Collider[] hits = Physics.OverlapSphere(
                transform.position,
                explosionRadius,
                ~0,
                QueryTriggerInteraction.Ignore);
            HashSet<IDamageable> damaged = new HashSet<IDamageable>();

            for (int i = 0; i < hits.Length; i++)
            {
                IDamageable target = hits[i].GetComponentInParent<IDamageable>();
                if (target == null || !target.IsAlive || !damaged.Add(target))
                {
                    continue;
                }

                target.TakeDamage(explosionDamage);
            }
        }

        private void SetVisible(bool visible)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = visible;
            }

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = visible;
            }
        }

        private void OnGUI()
        {
            if (state == BombState.Carried && carried)
            {
                GUI.Label(new Rect(Screen.width * 0.5f - 150f, Screen.height - 90f, 300f, 30f),
                    site != null && site.ContainsPlayer ? "Hold F to plant" : "Bomb carried — go to site A");

                if (site != null && site.ContainsPlayer)
                {
                    GUI.Box(new Rect(Screen.width * 0.5f - 120f, Screen.height - 60f, 240f, 18f), "");
                    GUI.Box(new Rect(Screen.width * 0.5f - 120f, Screen.height - 60f, 240f * PlantProgress, 18f), "");
                }
            }

            if (state == BombState.Planted)
            {
                bool inSite = site != null && site.ContainsPlayer;
                GUI.Label(new Rect(Screen.width * 0.5f - 180f, Screen.height - 90f, 360f, 30f),
                    inSite ? "Hold F to defuse" : $"Bomb planted: {remaining:F1}s");

                if (inSite && allowPlayerDefuse)
                {
                    GUI.Box(new Rect(Screen.width * 0.5f - 120f, Screen.height - 60f, 240f, 18f), "");
                    GUI.Box(new Rect(Screen.width * 0.5f - 120f, Screen.height - 60f, 240f * DefuseProgress, 18f), "");
                }
            }
        }
    }
}
