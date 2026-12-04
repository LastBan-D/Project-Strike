using UnityEngine;

namespace ProjectStrike.Player
{
    [RequireComponent(typeof(CharacterController))]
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

        private CharacterController controller;
        private PlayerInputHandler input;
        private float verticalVelocity;
        private bool isCrouching;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputHandler>();
        }

        private void Update()
        {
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
            Vector3 start = transform.position + Vector3.up * 0.9f;
            float distance = standHeight - crouchHeight + 0.1f;
            int playerLayer = LayerMask.NameToLayer("Player");
            int mask = playerLayer >= 0 ? ~(1 << playerLayer) : ~0;
            return !Physics.SphereCast(start, 0.3f, Vector3.up, out RaycastHit hit, distance, mask, QueryTriggerInteraction.Ignore);
        }

        private void UpdateCrouchHeight()
        {
            float targetHeight = isCrouching ? crouchHeight : standHeight;
            controller.height = Mathf.Lerp(controller.height, targetHeight, 12f * Time.deltaTime);
            controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

            if (cameraPivot != null)
            {
                Vector3 local = cameraPivot.localPosition;
                local.y = Mathf.Lerp(local.y, targetHeight - 0.15f, 12f * Time.deltaTime);
                cameraPivot.localPosition = local;
            }
        }
    }
}
