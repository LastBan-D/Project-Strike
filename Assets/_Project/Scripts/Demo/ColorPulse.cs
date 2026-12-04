using UnityEngine;

namespace ProjectStrike.Demo
{
    public class ColorPulse : MonoBehaviour
    {
        [SerializeField] private Color firstColor = new Color(0.2f, 0.7f, 1f);
        [SerializeField] private Color secondColor = new Color(1f, 0.3f, 0.2f);
        [SerializeField] private float speed = 1.5f;

        private Renderer targetRenderer;

        private void Awake()
        {
            targetRenderer = GetComponent<Renderer>();
        }

        private void Update()
        {
            if (targetRenderer == null)
            {
                return;
            }

            float t = (Mathf.Sin(Time.time * speed) + 1f) * 0.5f;
            targetRenderer.material.SetColor("_BaseColor", Color.Lerp(firstColor, secondColor, t));
        }
    }
}
