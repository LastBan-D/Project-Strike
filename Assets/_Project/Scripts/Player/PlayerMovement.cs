using ProjectStrike.Combat;
using ProjectStrike.GameMode;
using UnityEngine;

namespace ProjectStrike.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 8f;
        [SerializeField] private float crouchSpeed = 2.5f;
        [SerializeField] private float jumpHeight = 1.1f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float standHeight = 1.6f;
        [SerializeField] private float crouchHeight = 1f;
        [SerializeField] private float eyeHeight = 1.6f;
        [SerializeField] private float crouchEyeHeight = 1f;

        private CharacterController controller;
        private PlayerInputHandler input;
        private HealthComponent health;
        private float verticalVelocity;
        private bool isCrouching;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputHandler>();
            health = GetComponent<HealthComponent>();
        }

        public void ResetState()
        {
            verticalVelocity = 0f;
            isCrouching = false;
            controller.height = standHeight;
            controller.center = new Vector3(0f, standHeight * 0.5f, 0f);

            if (cameraPivot != null)
            {
                Vector3 local = cameraPivot.localPosition;
                local.y = eyeHeight;
                cameraPivot.localPosition = local;
            }
        }

        private void Update()
        {
            if (input == null || (health != null && !health.IsAlive))
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            if (RoundManager.Instance != null && !RoundManager.Instance.CanAct)
            {
                return;
            }

            bool wantsCrouch = input.CrouchHeld;
            if (!wantsCrouch && isCrouching && !CanStandUp())
            {
                wantsCrouch = true;
            }

            isCrouching = wantsCrouch;

            float speed = isCrouching ? crouchSpeed : (input.SprintHeld ? sprintSpeed : walkSpeed);
            Vector2 move = input.Move;
            Vector3 direction = transform.right * move.x + transform.forward * move.y;
            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            if (controller.isGrounded)
            {
                if (verticalVelocity < 0f)
                {
                    verticalVelocity = -2f;
                }

                if (input.JumpPressed && !isCrouching)
                {
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                }
            }

            verticalVelocity += gravity * Time.deltaTime;
            Vector3 velocity = direction * speed + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);

            UpdateCrouchHeight();
        }

        private bool CanStandUp()
        {
            float radius = Mathf.Max(0.05f, controller.radius - 0.02f);
            Vector3 bottom = transform.position + Vector3.up * radius;
            Vector3 top = transform.position + Vector3.up * (standHeight - radius);
            int playerLayer = LayerMask.NameToLayer("Player");
            int mask = playerLayer >= 0 ? ~(1 << playerLayer) : ~0;
            return !Physics.CheckCapsule(bottom, top, radius, mask, QueryTriggerInteraction.Ignore);
        }

        private void UpdateCrouchHeight()
        {
            float targetHeight = isCrouching ? crouchHeight : standHeight;
            controller.height = Mathf.Lerp(controller.height, targetHeight, 12f * Time.deltaTime);
            controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

            if (cameraPivot != null)
            {
                float targetEye = isCrouching ? crouchEyeHeight : eyeHeight;
                Vector3 local = cameraPivot.localPosition;
                local.y = Mathf.Lerp(local.y, targetEye, 12f * Time.deltaTime);
                cameraPivot.localPosition = local;
            }
        }
    }
}
