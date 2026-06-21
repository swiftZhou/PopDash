using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 方块缓慢呼吸缩放（0.9 ↔ 1.1 循环）
    /// </summary>
    public class BlockBreath : MonoBehaviour
    {
        [SerializeField] private float minScale = 0.9f;
        [SerializeField] private float maxScale = 1.1f;
        [SerializeField] private float cycleDuration = 2.4f;

        private float _baseSize = 1f;
        private bool _isActive;

        public void Begin(float baseSize)
        {
            _baseSize = baseSize;
            _isActive = true;
        }

        public void Stop()
        {
            _isActive = false;
        }

        private void Update()
        {
            if (!_isActive)
                return;

            float wave = (Mathf.Sin(Time.time * Mathf.PI * 2f / cycleDuration) + 1f) * 0.5f;
            float scale = Mathf.Lerp(minScale, maxScale, wave) * _baseSize;
            transform.localScale = Vector3.one * scale;
        }
    }
}
