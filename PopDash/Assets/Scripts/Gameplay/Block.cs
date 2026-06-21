using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 可点击的彩色方块：负责显示颜色与点击判定
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(BlockFall))]
    [RequireComponent(typeof(BlockBreath))]
    public class Block : MonoBehaviour
    {
        [Header("爆炸效果（可选）")]
        [SerializeField] private ParticleSystem explodeParticles;
        [SerializeField] private float destroyDelay = 0.15f;

        private SpriteRenderer _spriteRenderer;
        private BlockBreath _breath;
        private bool _isDestroying;

        public Color BlockColor { get; private set; }

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _breath = GetComponent<BlockBreath>();
        }

        public void Initialize(Color color, float size = 1f, float fallSpeed = 2f)
        {
            BlockColor = color;
            var colorIndex = NeonCrystalSprites.IndexOfBlockColor(color);
            _spriteRenderer.sprite = NeonCrystalSprites.GetCrystalSprite(colorIndex);
            _spriteRenderer.color = Color.white;
            transform.localScale = Vector3.zero;

            if (TryGetComponent(out BlockFall blockFall))
                blockFall.SetFallSpeed(fallSpeed);

            StartCoroutine(SpawnScaleIn(size));
        }

        private System.Collections.IEnumerator SpawnScaleIn(float targetSize)
        {
            const float duration = 0.18f;
            float elapsed = 0f;
            Vector3 target = Vector3.one * targetSize;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float eased = 1f - (1f - t) * (1f - t);
                transform.localScale = target * eased;
                yield return null;
            }

            transform.localScale = target;
            _breath?.Begin(targetSize);
        }

        /// <summary>由 TouchInputManager 或 OnMouseDown 调用</summary>
        public void OnTapped()
        {
            if (_isDestroying)
                return;

            GameManager.Instance?.OnBlockClicked(this);
        }

        private void OnMouseDown()
        {
            OnTapped();
        }

        /// <summary>正确点击时的消失动画</summary>
        public void PlayDestroyEffect()
        {
            if (_isDestroying)
                return;

            _isDestroying = true;
            _breath?.Stop();
            GetComponent<Collider2D>().enabled = false;

            if (TryGetComponent(out BlockFall fall))
                fall.enabled = false;

            PopParticleEffect.Play(transform.position, BlockColor);

            if (explodeParticles != null)
            {
                var main = explodeParticles.main;
                main.startColor = BlockColor;
                explodeParticles.Play();
            }

            // 简单缩放爆炸
            LeanScaleDestroy();
        }

        private void LeanScaleDestroy()
        {
            // 无 LeanTween 依赖，用协程做缩放
            StartCoroutine(ScaleAndDestroy());
        }

        private System.Collections.IEnumerator ScaleAndDestroy()
        {
            float elapsed = 0f;
            Vector3 startScale = transform.localScale;

            while (elapsed < destroyDelay)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / destroyDelay;
                transform.localScale = startScale * (1f + t * 0.5f);
                if (_spriteRenderer != null)
                {
                    Color c = _spriteRenderer.color;
                    c.a = 1f - t;
                    _spriteRenderer.color = c;
                }
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
