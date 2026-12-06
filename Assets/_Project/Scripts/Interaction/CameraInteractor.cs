using ProjectStrike.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectStrike.Interaction
{
    [RequireComponent(typeof(Camera))]
    public class CameraInteractor : MonoBehaviour
    {
        [SerializeField] private float maxDistance = 3f;
        [SerializeField] private LayerMask interactableMask;
        [SerializeField] private Key interactKey = Key.E;

        private Camera viewCamera;
        private PlayerInputHandler playerInput;
        private IInteractable current;

        private void Awake()
        {
            viewCamera = GetComponent<Camera>();
            playerInput = GetComponentInParent<PlayerInputHandler>();
        }

        private void Update()
        {
            current = null;

            if (viewCamera == null || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance, interactableMask))
            {
                current = hit.collider.GetComponentInParent<IInteractable>();
            }

            bool pressed = playerInput != null
                ? playerInput.InteractPressed
                : (Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame);

            if (current != null && pressed)
            {
                current.Interact();
            }
        }

        private void OnGUI()
        {
            if (current == null)
            {
                return;
            }

            GUI.Label(new Rect(Screen.width * 0.5f - 150f, Screen.height * 0.75f, 300f, 30f), current.Prompt);
        }
    }
}
