using UnityEngine;

namespace ProjectStrike.GameMode
{
    [RequireComponent(typeof(BoxCollider))]
    public class BombSite : MonoBehaviour
    {
        public bool ContainsPlayer { get; private set; }

        private void Reset()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            box.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                ContainsPlayer = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                ContainsPlayer = false;
            }
        }
    }
}
