using System.Collections;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Brief scale punch for UI text (score feedback)
    /// </summary>
    public class UIScalePunch : MonoBehaviour
    {
        [SerializeField] private float punchScale = 1.2f;
        [SerializeField] private float duration = 0.12f;

        private Coroutine _routine;
        private Vector3 _baseScale = Vector3.one;

        public void Configure(float punchScale, float duration)
        {
            this.punchScale = punchScale;
            this.duration = duration;
        }

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        public void Punch()
        {
            if (!isActiveAndEnabled)
                return;

            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(PunchRoutine());
        }

        private IEnumerator PunchRoutine()
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = t < 0.5f
                    ? Mathf.Lerp(1f, punchScale, t * 2f)
                    : Mathf.Lerp(punchScale, 1f, (t - 0.5f) * 2f);
                transform.localScale = _baseScale * scale;
                yield return null;
            }

            transform.localScale = _baseScale;
            _routine = null;
        }
    }
}
