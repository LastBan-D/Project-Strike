using UnityEngine;

namespace ProjectStrike.Demo
{
    public class Rotator : MonoBehaviour
    {
        [SerializeField] private Vector3 axis = Vector3.up;
        [SerializeField] private float degreesPerSecond = 60f;

        private void Update()
        {
            transform.Rotate(axis * degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
