using UnityEngine;

namespace ProjectStrike.Demo
{
    public class LifecycleLogger : MonoBehaviour
    {
        private void Awake()
        {
            Debug.Log($"[Lifecycle] Awake {name}");
        }

        private void OnEnable()
        {
            Debug.Log($"[Lifecycle] OnEnable {name}");
        }

        private void Start()
        {
            Debug.Log($"[Lifecycle] Start {name}");
        }

        private void OnDestroy()
        {
            Debug.Log($"[Lifecycle] OnDestroy {name}");
        }
    }
}
