using System.Collections;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 点错颜色时轻微屏幕震动
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        [SerializeField] private float duration = 0.2f;
        [SerializeField] private float magnitude = 0.15f;

        private Vector3 _originalPos;
        private Coroutine _shakeRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            _originalPos = transform.localPosition;
        }

        public void Shake(float magnitudeMultiplier = 1f)
        {
            Shake(duration, magnitude * magnitudeMultiplier);
        }

        public void Shake(float shakeDuration, float shakeMagnitude)
        {
            if (!isActiveAndEnabled)
                return;

            if (_shakeRoutine != null)
                StopCoroutine(_shakeRoutine);

            _shakeRoutine = StartCoroutine(ShakeRoutine(shakeDuration, shakeMagnitude));
        }

        private IEnumerator ShakeRoutine(float shakeDuration, float shakeMagnitude)
        {
            float elapsed = 0f;
            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                float x = Random.Range(-1f, 1f) * shakeMagnitude;
                float y = Random.Range(-1f, 1f) * shakeMagnitude;
                transform.localPosition = _originalPos + new Vector3(x, y, 0f);
                yield return null;
            }

            transform.localPosition = _originalPos;
            _shakeRoutine = null;
        }
    }
}
