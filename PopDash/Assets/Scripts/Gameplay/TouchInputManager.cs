using System.Collections;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 统一处理鼠标与触屏点击：炸弹一击必杀，点错扣命，点对交给 GameManager
    /// </summary>
    public class TouchInputManager : MonoBehaviour
    {
        private const float BombGameOverDelay = 0.5f;

        public static TouchInputManager Instance { get; private set; }

        private Camera _camera;
        private Coroutine _bombGameOverRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _camera = Camera.main;

            PopParticleEffect.EnsureInstance();
        }

        private void Update()
        {
            if (!TryGetTapPosition(out Vector2 screenPos))
                return;

            var game = GameManager.Instance;
            if (game == null || game.State != GameState.Playing)
                return;

            if (_camera == null)
                _camera = Camera.main;
            if (_camera == null)
                return;

            Vector2 worldPos = _camera.ScreenToWorldPoint(screenPos);
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

            if (hit.collider == null || !hit.collider.TryGetComponent(out Block block))
                return;

            if (block.isBomb)
            {
                HandleBombClick(block, game);
                return;
            }

            var colorManager = ColorManager.Instance;
            if (colorManager != null && colorManager.IsCorrectColor(block.ColorIndex))
            {
                block.OnTapped();
                return;
            }

            block.PlayDestroyEffect();
            game.LoseLife();
        }

        private void HandleBombClick(Block block, GameManager game)
        {
            if (_bombGameOverRoutine != null)
                return;

            block.PlayDestroyEffect();

            var fx = PopParticleEffect.EnsureInstance();
            fx.PlayExplosion(block.transform.position);

            game.LoseAllLives();
            MobileHaptics.PlayBombImpact();
            CameraShake.Instance?.Shake(0.3f, 0.4f);
            _bombGameOverRoutine = StartCoroutine(DelayedGameOver(BombGameOverDelay, game));
        }

        private IEnumerator DelayedGameOver(float delay, GameManager game)
        {
            yield return new WaitForSeconds(delay);

            if (game != null && game.State == GameState.Playing)
                game.EndGame();

            _bombGameOverRoutine = null;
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
