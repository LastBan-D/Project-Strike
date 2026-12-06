using System.Collections;
using ProjectStrike.GameMode;
using ProjectStrike.Player;
using UnityEngine;

namespace ProjectStrike.Combat
{
    [RequireComponent(typeof(HealthComponent))]
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float respawnDelay = 3f;

        private HealthComponent health;
        private CharacterController controller;
        private Vector3 startPosition;
        private Quaternion startRotation;
        private bool respawning;

        private void Start()
        {
            health = GetComponent<HealthComponent>();
            controller = GetComponent<CharacterController>();
            startPosition = transform.position;
            startRotation = transform.rotation;
            health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.Died -= OnDied;
            }
        }

        private void OnDied()
        {
            if (!respawning)
            {
                StartCoroutine(RespawnRoutine());
            }
        }

        private IEnumerator RespawnRoutine()
        {
            respawning = true;
            yield return new WaitForSeconds(respawnDelay);

            if (RoundManager.Instance != null && RoundManager.Instance.State == ProjectStrike.Core.RoundState.RoundOver)
            {
                respawning = false;
                yield break;
            }

            if (controller != null)
            {
                controller.enabled = false;
            }

            Transform spawn = spawnPoint;
            if (RoundManager.Instance != null)
            {
                spawn = RoundManager.Instance.GetPlayerSpawn();
            }

            transform.position = spawn != null ? spawn.position : startPosition;
            transform.rotation = spawn != null ? spawn.rotation : startRotation;

            if (controller != null)
            {
                controller.enabled = true;
            }

            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.ResetState();
            }

            PlayerLook playerLook = GetComponent<PlayerLook>();
            if (playerLook != null)
            {
                playerLook.ResetLook();
            }

            WeaponController weapon = GetComponent<WeaponController>();
            if (weapon != null)
            {
                weapon.ResetState();
            }

            health.ResetHealth();
            respawning = false;
        }
    }
}
