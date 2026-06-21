using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 可点击的彩色方块：负责显示颜色与点击判定
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class Block : MonoBehaviour
    {
        [Header("爆炸效果（可选）")]
        [SerializeField] private ParticleSystem explodeParticles;
        [SerializeField] private float destroyDelay = 0.15f;

        private SpriteRenderer _spriteRenderer;
        private bool _isDestroying;

        public Color BlockColor { get; private set; }

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Initialize(Color color, float size = 1f)
        {
            BlockColor = color;
            _spriteRenderer.color = color;
            transform.localScale = Vector3.one * size;
        }

        private void OnMouseDown()
        {
            if (_isDestroying)
                return;

            GameManager.Instance?.OnBlockClicked(this);
        }

        /// <summary>正确点击时的消失动画</summary>
        public void PlayDestroyEffect()
        {
            if (_isDestroying)
                return;

            _isDestroying = true;
            GetComponent<Collider2D>().enabled = false;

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
