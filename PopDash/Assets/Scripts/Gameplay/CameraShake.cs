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

        public void Shake()
        {
            if (!isActiveAndEnabled)
                return;

            if (_shakeRoutine != null)
                StopCoroutine(_shakeRoutine);

            _shakeRoutine = StartCoroutine(ShakeRoutine());
        }

        private IEnumerator ShakeRoutine()
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;
                transform.localPosition = _originalPos + new Vector3(x, y, 0f);
                yield return null;
            }

            transform.localPosition = _originalPos;
            _shakeRoutine = null;
        }
    }
}
