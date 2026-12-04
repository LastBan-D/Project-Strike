using System.Collections;
using UnityEngine;

namespace ProjectStrike.Interaction
{
    public class DoorInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform pivot;
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float degreesPerSecond = 180f;

        private Quaternion closedRotation;
        private Quaternion openRotation;
        private bool isOpen;

        public string Prompt { get { return isOpen ? "Закрыть дверь [E]" : "Открыть дверь [E]"; } }

        private void Start()
        {
            if (pivot == null)
            {
                pivot = transform;
            }

            closedRotation = pivot.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        }

        public void Interact()
        {
            isOpen = !isOpen;
            StopAllCoroutines();
            StartCoroutine(RotateTo(isOpen ? openRotation : closedRotation));
        }

        private IEnumerator RotateTo(Quaternion target)
        {
            while (Quaternion.Angle(pivot.localRotation, target) > 0.1f)
            {
                pivot.localRotation = Quaternion.RotateTowards(
                    pivot.localRotation,
                    target,
                    degreesPerSecond * Time.deltaTime);
                yield return null;
            }

            pivot.localRotation = target;
        }
    }
}
