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

        private PlayerInputHandler playerInput;
        private RoundManager roundManager;
        private Renderer[] renderers;
        private Collider[] colliders;
        private BombState state = BombState.Carried;
        private bool carried;
        private float plantProgress;
        private float remaining;

        public BombState State { get { return state; } }
        public bool IsPlanted { get { return state == BombState.Planted; } }
        public float Remaining { get { return remaining; } }
        public float PlantProgress { get { return Mathf.Clamp01(plantProgress / plantDuration); } }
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

        public void PickUp(GameObject player)
        {
            if (carried || state != BombState.Carried)
            {
                return;
            }

            if (roundManager != null && roundManager.State != RoundState.Playing)
            {
                return;
            }

            carried = true;
            playerInput = player.GetComponentInParent<PlayerInputHandler>();
            SetVisible(false);
            Debug.Log("[Bomb] Picked up");
        }

        private void Update()
        {
            if (state == BombState.Planted)
            {
                remaining -= Time.deltaTime;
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
            if (inSite && playerInput.PlantHeld)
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
            Debug.Log("[Bomb] Exploded");

            if (roundManager != null)
            {
                roundManager.OnBombExploded();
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
                GUI.Label(new Rect(Screen.width * 0.5f - 150f, Screen.height - 70f, 300f, 30f),
                    $"Bomb planted: {remaining:F1}s");
            }
        }
    }
}
