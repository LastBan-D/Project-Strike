using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectStrike.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;

        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction fireAction;
        private InputAction jumpAction;
        private InputAction sprintAction;
        private InputAction crouchAction;
        private InputAction reloadAction;
        private InputAction interactAction;
        private InputAction plantAction;

        public Vector2 Move { get { return moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero; } }
        public Vector2 Look { get { return lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero; } }
        public bool FirePressed { get { return fireAction != null && fireAction.WasPressedThisFrame(); } }
        public bool FireHeld { get { return fireAction != null && fireAction.IsPressed(); } }
        public bool JumpPressed { get { return jumpAction != null && jumpAction.WasPressedThisFrame(); } }
        public bool SprintHeld { get { return sprintAction != null && sprintAction.IsPressed(); } }
        public bool CrouchHeld { get { return crouchAction != null && crouchAction.IsPressed(); } }
        public bool ReloadPressed { get { return reloadAction != null && reloadAction.WasPressedThisFrame(); } }
        public bool InteractPressed { get { return interactAction != null && interactAction.WasPressedThisFrame(); } }
        public bool PlantHeld { get { return plantAction != null && plantAction.IsPressed(); } }

        private void Awake()
        {
            InputActionMap map = actions.FindActionMap("Player", true);
            moveAction = map.FindAction("Move", true);
            lookAction = map.FindAction("Look", true);
            fireAction = map.FindAction("Attack", true);
            jumpAction = map.FindAction("Jump", true);
            sprintAction = map.FindAction("Sprint", true);
            crouchAction = map.FindAction("Crouch", true);
            reloadAction = map.FindAction("Reload", true);
            interactAction = map.FindAction("Interact", true);
            plantAction = map.FindAction("Plant", true);
        }

        private void OnEnable()
        {
            actions.FindActionMap("Player").Enable();
        }

        private void OnDisable()
        {
            actions.FindActionMap("Player").Disable();
        }
    }
}
