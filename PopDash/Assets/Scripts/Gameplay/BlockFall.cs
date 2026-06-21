using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 方块从屏幕上方下落，超出屏幕底部自动销毁
    /// </summary>
    public class BlockFall : MonoBehaviour
    {
        private float _fallSpeed;
        private Camera _camera;
        private float _destroyBelowY;

        public void SetFallSpeed(float speed)
        {
            _fallSpeed = speed;
        }

        private void Start()
        {
            _camera = Camera.main;
            UpdateDestroyThreshold();
        }

        private void Update()
        {
            if (_fallSpeed <= 0f)
                return;

            transform.position += Vector3.down * (_fallSpeed * Time.deltaTime);

            if (transform.position.y < _destroyBelowY)
                Destroy(gameObject);
        }

        private void UpdateDestroyThreshold()
        {
            if (_camera == null)
                _camera = Camera.main;
            if (_camera == null)
                return;

            _destroyBelowY = -_camera.orthographicSize - 1f;
        }
    }
}
