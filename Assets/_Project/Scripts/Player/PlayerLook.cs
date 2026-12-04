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

        private PlayerInputHandler input;
        private float pitch;

        private void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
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

            Vector2 look = input.Look;
            transform.Rotate(0f, look.x * sensitivity, 0f, Space.Self);

            pitch = Mathf.Clamp(pitch - look.y * sensitivity, minPitch, maxPitch);
            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }
    }
}
