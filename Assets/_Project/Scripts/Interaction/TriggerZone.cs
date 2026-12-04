using UnityEngine;

namespace ProjectStrike.Interaction
{
    public class TriggerZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"[Trigger] Enter: {other.name}");
        }

        private void OnTriggerExit(Collider other)
        {
            Debug.Log($"[Trigger] Exit: {other.name}");
        }
    }
}
