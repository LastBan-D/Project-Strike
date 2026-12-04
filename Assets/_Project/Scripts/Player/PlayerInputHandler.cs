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

        public bool FirePressed
        {
            get
            {
                return (fireAction != null && fireAction.WasPressedThisFrame())
                    || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            }
        }

        public bool FireHeld
        {
            get
            {
                return (fireAction != null && fireAction.IsPressed())
                    || (Mouse.current != null && Mouse.current.leftButton.isPressed);
            }
        }

        public bool JumpPressed
        {
            get
            {
                return (jumpAction != null && jumpAction.WasPressedThisFrame())
                    || (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);
            }
        }

        public bool SprintHeld
        {
            get
            {
                return (sprintAction != null && sprintAction.IsPressed())
                    || (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed);
            }
        }

        public bool CrouchHeld
        {
            get
            {
                return (crouchAction != null && crouchAction.IsPressed())
                    || (Keyboard.current != null && (Keyboard.current.cKey.isPressed || Keyboard.current.leftCtrlKey.isPressed));
            }
        }

        public bool ReloadPressed
        {
            get
            {
                return (reloadAction != null && reloadAction.WasPressedThisFrame())
                    || (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame);
            }
        }

        public bool InteractPressed
        {
            get
            {
                return (interactAction != null && interactAction.WasPressedThisFrame())
                    || (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame);
            }
        }

        public bool PlantHeld
        {
            get
            {
                return (plantAction != null && plantAction.IsPressed())
                    || (Keyboard.current != null && Keyboard.current.fKey.isPressed);
            }
        }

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
