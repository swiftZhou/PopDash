using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 统一处理鼠标与触屏点击，转发给 Block（移动端 OnMouseDown 无效）
    /// </summary>
    public class TouchInputManager : MonoBehaviour
    {
        public static TouchInputManager Instance { get; private set; }

        private Camera _camera;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _camera = Camera.main;
        }

        private void Update()
        {
            if (!TryGetTapPosition(out Vector2 screenPos))
                return;

            if (_camera == null)
                _camera = Camera.main;
            if (_camera == null)
                return;

            Vector2 worldPos = _camera.ScreenToWorldPoint(screenPos);
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

            if (hit.collider != null && hit.collider.TryGetComponent(out Block block))
                block.OnTapped();
        }

        private static bool TryGetTapPosition(out Vector2 screenPos)
        {
            if (Input.GetMouseButtonDown(0))
            {
                screenPos = Input.mousePosition;
                return true;
            }

            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                screenPos = Input.GetTouch(0).position;
                return true;
            }

            screenPos = default;
            return false;
        }
    }
}
