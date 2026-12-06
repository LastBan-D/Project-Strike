using ProjectStrike.Combat;
using ProjectStrike.Core;
using ProjectStrike.GameMode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectStrike.Player
{
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float sensitivity = 0.12f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;
        [SerializeField] private float recoilRecoverySpeed = 10f;

        private PlayerInputHandler input;
        private HealthComponent health;
        private float pitch;
        private float recoilOffset;

        private void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
            health = GetComponent<HealthComponent>();
        }

        public void ResetLook()
        {
            pitch = 0f;
            recoilOffset = 0f;
            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.identity;
            }
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void ApplyRecoil(float degrees)
        {
            recoilOffset = Mathf.Clamp(recoilOffset + degrees, 0f, 20f);
        }

        private void Update()
        {
            if (RoundManager.Instance != null && RoundManager.Instance.State == RoundState.RoundOver)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                return;
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                bool locked = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = locked;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            if (RoundManager.Instance != null && !RoundManager.Instance.CanAct)
            {
                return;
            }

            if (input != null && (health == null || health.IsAlive))
            {
                Vector2 look = input.Look;
                transform.Rotate(0f, look.x * sensitivity, 0f, Space.Self);
                pitch = Mathf.Clamp(pitch - look.y * sensitivity, minPitch, maxPitch);
            }

            recoilOffset = Mathf.MoveTowards(recoilOffset, 0f, recoilRecoverySpeed * Time.deltaTime);

            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(
                    Mathf.Clamp(pitch - recoilOffset, minPitch, maxPitch),
                    0f,
                    0f);
            }
        }
    }
}
