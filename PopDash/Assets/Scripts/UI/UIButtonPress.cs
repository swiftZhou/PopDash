using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PopDash
{
    /// <summary>
    /// Capsule button press: scale down to 0.95 then spring back on release.
    /// </summary>
    public class UIButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float pressedScale = 0.95f;
        [SerializeField] private float pressDuration = 0.08f;
        [SerializeField] private float releaseDuration = 0.14f;

        private Coroutine _routine;
        private Vector3 _baseScale = Vector3.one;
        private bool _isPressed;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPressed = true;
            AnimateTo(_baseScale * pressedScale, pressDuration);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_isPressed)
                return;

            _isPressed = false;
            AnimateTo(_baseScale, releaseDuration, overshoot: 1.04f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_isPressed)
                return;

            _isPressed = false;
            AnimateTo(_baseScale, releaseDuration);
        }

        private void AnimateTo(Vector3 target, float duration, float overshoot = 1f)
        {
            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(AnimateRoutine(target, duration, overshoot));
        }

        private IEnumerator AnimateRoutine(Vector3 target, float duration, float overshoot)
        {
            var start = transform.localScale;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var eased = 1f - (1f - t) * (1f - t);
                transform.localScale = Vector3.LerpUnclamped(start, target, eased);
                yield return null;
            }

            transform.localScale = target;

            if (overshoot > 1f && !_isPressed)
            {
                var peak = _baseScale * overshoot;
                elapsed = 0f;
                const float bounce = 0.1f;
                while (elapsed < bounce)
                {
                    elapsed += Time.unscaledDeltaTime;
                    var t = elapsed / bounce;
                    transform.localScale = Vector3.Lerp(peak, _baseScale, t);
                    yield return null;
                }

                transform.localScale = _baseScale;
            }

            _routine = null;
        }
    }
}
