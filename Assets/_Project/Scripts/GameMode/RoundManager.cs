using System.Collections;
using ProjectStrike.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectStrike.GameMode
{
    public class RoundManager : MonoBehaviour
    {
        [SerializeField] private float roundDuration = 120f;
        [SerializeField] private float freezeTime = 3f;
        [SerializeField] private float restartDelay = 5f;
        [SerializeField] private Transform attackersSpawn;
        [SerializeField] private Transform defendersSpawn;
        [SerializeField] private Team playerTeam = Team.Attackers;
        [SerializeField] private bool showDebugGui;

        private RoundTimer roundTimer;
        private float freezeRemaining;
        private ProjectStrike.Combat.HealthComponent playerHealth;

        public static RoundManager Instance { get; private set; }
        public RoundState State { get; private set; }
        public string Result { get; private set; }
        public Team PlayerTeam { get { return playerTeam; } }
        public bool CanAct { get { return State == RoundState.Playing || State == RoundState.BombPlanted; } }

        public Transform GetPlayerSpawn()
        {
            if (playerTeam == Team.Defenders && defendersSpawn != null)
            {
                return defendersSpawn;
            }

            if (attackersSpawn != null)
            {
                return attackersSpawn;
            }

            return defendersSpawn;
        }

        public float Remaining
        {
            get
            {
                if (State == RoundState.FreezeTime)
                {
                    return freezeRemaining;
                }

                return roundTimer != null ? roundTimer.Remaining : 0f;
            }
        }

        private void Awake()
        {
            Instance = this;
            roundTimer = new RoundTimer(roundDuration);
            State = RoundState.FreezeTime;
            freezeRemaining = freezeTime;
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<ProjectStrike.Combat.HealthComponent>();
                if (playerHealth != null)
                {
                    playerHealth.Died += OnPlayerDied;
                }

                Transform spawn = GetPlayerSpawn();
                if (spawn != null)
                {
                    CharacterController controller = player.GetComponent<CharacterController>();
                    if (controller != null)
                    {
                        controller.enabled = false;
                    }

                    player.transform.position = spawn.position;
                    player.transform.rotation = spawn.rotation;

                    if (controller != null)
                    {
                        controller.enabled = true;
                    }
                }
            }
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.Died -= OnPlayerDied;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (State == RoundState.FreezeTime)
            {
                freezeRemaining -= Time.deltaTime;
                if (freezeRemaining <= 0f)
                {
                    State = RoundState.Playing;
                    roundTimer.Start();
                    Debug.Log("[Round] Live");
                }
                return;
            }

            if (State == RoundState.Playing)
            {
                roundTimer.Tick(Time.deltaTime);
                if (roundTimer.IsExpired)
                {
                    EndRound(Team.Defenders, "time expired");
                }
            }
        }

        public void OnBombPlanted()
        {
            if (State != RoundState.Playing)
            {
                return;
            }

            State = RoundState.BombPlanted;
            roundTimer.Stop();
            Debug.Log("[Round] Bomb planted");
        }

        public void OnBombExploded()
        {
            if (State == RoundState.Playing || State == RoundState.BombPlanted)
            {
                EndRound(Team.Attackers, "bomb exploded");
            }
        }

        public void OnBombDefused()
        {
            if (State == RoundState.Playing || State == RoundState.BombPlanted)
            {
                EndRound(Team.Defenders, "bomb defused");
            }
        }

        private void OnPlayerDied()
        {
            // In this single-player training round the player is the only attacker.
            // Once the bomb is planted, the round continues until it explodes or is defused.
            if (State == RoundState.Playing)
            {
                EndRound(Team.Defenders, "attackers eliminated");
            }
        }

        private void EndRound(Team winner, string reason)
        {
            if (State == RoundState.RoundOver)
            {
                return;
            }

            State = RoundState.RoundOver;
            Result = $"{winner} win: {reason}";
            MatchScore.AddWin(winner);
            roundTimer.Stop();
            Debug.Log("[Round] " + Result);
            StartCoroutine(RestartAfterDelay());
        }

        public void RestartNow()
        {
            StopAllCoroutines();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private IEnumerator RestartAfterDelay()
        {
            yield return new WaitForSeconds(restartDelay);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnGUI()
        {
            if (!showDebugGui)
            {
                return;
            }

            string text = State == RoundState.FreezeTime
                ? $"Freeze: {Mathf.CeilToInt(freezeRemaining)}"
                : State == RoundState.Playing
                    ? $"Round: {Mathf.CeilToInt(roundTimer.Remaining)}"
                    : State == RoundState.BombPlanted
                        ? "Bomb planted"
                        : Result;

            GUI.Label(new Rect(Screen.width * 0.5f - 200f, 40f, 400f, 30f), text);
        }
    }
}
