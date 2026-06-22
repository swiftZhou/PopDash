using UnityEngine;

namespace PopDash
{
    /// <summary>Subtle scale pulse to draw attention (e.g. revive CTA).</summary>
    public class UIBreathScale : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.035f;
        [SerializeField] private float speed = 2.2f;

        private Vector3 _baseScale = Vector3.one;

        private void OnEnable()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            var pulse = 1f + amplitude * Mathf.Sin(Time.unscaledTime * speed);
            transform.localScale = _baseScale * pulse;
        }
    }
}
