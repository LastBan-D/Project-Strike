using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectStrike.Interaction
{
    public class CameraInteractor : MonoBehaviour
    {
        [SerializeField] private float maxDistance = 3f;
        [SerializeField] private LayerMask interactableMask;
        [SerializeField] private Key interactKey = Key.E;

        private Camera viewCamera;
        private IInteractable current;

        private void Awake()
        {
            viewCamera = GetComponent<Camera>();
        }

        private void Update()
        {
            current = null;

            Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance, interactableMask))
            {
                current = hit.collider.GetComponentInParent<IInteractable>();
            }

            if (current != null && Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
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
