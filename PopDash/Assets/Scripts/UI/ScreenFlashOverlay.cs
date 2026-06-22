using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Full-screen color flash (e.g. red on lose life).
    /// </summary>
    public class ScreenFlashOverlay : MonoBehaviour
    {
        [SerializeField] private Image overlay;
        [SerializeField] private float startAlpha = 0.5f;
        [SerializeField] private float duration = 0.35f;

        private Coroutine _routine;

        public void Configure(Image image, float flashStartAlpha = 0.5f, float flashDuration = 0.35f)
        {
            overlay = image;
            startAlpha = flashStartAlpha;
            duration = flashDuration;
            SetAlpha(0f);
        }

        public void FlashRed()
        {
            Flash(new Color(1f, 0.12f, 0.12f, startAlpha));
        }

        public void Clear()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }

            SetAlpha(0f);
        }

        public void Flash(Color color)
        {
            if (overlay == null)
                return;

            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(FlashRoutine(color));
        }

        private IEnumerator FlashRoutine(Color color)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                SetColor(new Color(color.r, color.g, color.b, color.a * (1f - t)));
                yield return null;
            }

            SetAlpha(0f);
            _routine = null;
        }

        private void OnDisable()
        {
            Clear();
        }

        private void OnEnable()
        {
            Clear();
        }

        private void SetColor(Color c)
        {
            if (overlay != null)
                overlay.color = c;
        }

        private void SetAlpha(float alpha)
        {
            if (overlay == null)
                return;

            var c = overlay.color;
            c.a = alpha;
            overlay.color = c;
        }
    }
}
