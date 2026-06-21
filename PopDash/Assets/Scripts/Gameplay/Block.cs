using System.Collections;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 宝石方块（AI 成品水晶图）或炸弹
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BlockFall))]
    [RequireComponent(typeof(BlockBreath))]
    public class Block : MonoBehaviour
    {
        private const string BombSpritePath = "Crystals/bomb";
        private const string BombGlowChildName = "BombGlow";
        private const float BombRotateSpeed = 30f;

        [Header("类型")]
        public bool isBomb;

        [Header("炸弹高亮（仅 isBomb 时生效）")]
        [SerializeField] private Color glowColor = new Color(1f, 0.27f, 0f, 0.4f);
        [SerializeField] [Range(1f, 1.5f)] private float glowWidth = 1.18f;

        [Header("爆炸效果（可选）")]
        [SerializeField] private ParticleSystem explodeParticles;
        [SerializeField] private float destroyDelay = 0.15f;

        private SpriteRenderer _spriteRenderer;
        private SpriteRenderer _glowRenderer;
        private BlockBreath _breath;
        private Collider2D _collider;
        private bool _isDestroying;
        private int _colorIndex;

        public int ColorIndex => _colorIndex;
        public Color BlockColor => isBomb ? Color.black : GameColors.GetColor(_colorIndex);

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _breath = GetComponent<BlockBreath>();
            _collider = GetComponent<Collider2D>();

            if (isBomb)
                ApplyBombVisuals();
        }

        private void Start()
        {
            if (!isBomb)
                ApplyGemVisuals();
        }

        private void OnEnable()
        {
            GameColors.OnThemeChanged += HandleThemeChanged;
        }

        private void OnDisable()
        {
            GameColors.OnThemeChanged -= HandleThemeChanged;
        }

        private void Update()
        {
            if (isBomb && !_isDestroying)
                transform.Rotate(0f, 0f, BombRotateSpeed * Time.deltaTime);
        }

        public void Initialize(Color color, float size = 1f, float fallSpeed = 2f)
        {
            isBomb = false;
            _colorIndex = GameColors.IndexOf(color);
            RemoveBombGlow();
            EnsureGemCollider();
            ApplyGemVisuals();
            BeginSpawn(size, fallSpeed);
        }

        public void InitializeAsBomb(float size = 1f, float fallSpeed = 2f)
        {
            isBomb = true;
            ApplyBombVisuals();
            BeginSpawn(size, fallSpeed);
        }

        public void RefreshThemeSprite()
        {
            if (!isBomb && !_isDestroying)
                ApplyGemVisuals();
        }

        private void HandleThemeChanged()
        {
            RefreshThemeSprite();
        }

        private void ApplyGemVisuals()
        {
            if (_spriteRenderer == null)
                _spriteRenderer = GetComponent<SpriteRenderer>();

            _spriteRenderer.sprite = GameColors.LoadCrystalSprite(_colorIndex);
            _spriteRenderer.color = Color.white;
        }

        private void BeginSpawn(float size, float fallSpeed)
        {
            transform.localScale = Vector3.zero;

            if (TryGetComponent(out BlockFall blockFall))
                blockFall.SetFallSpeed(fallSpeed);

            StartCoroutine(SpawnScaleIn(size));
        }

        private void ApplyBombVisuals()
        {
            if (_spriteRenderer == null)
                _spriteRenderer = GetComponent<SpriteRenderer>();

            var bombSprite = Resources.Load<Sprite>(BombSpritePath);
            if (bombSprite != null)
                _spriteRenderer.sprite = bombSprite;

            _spriteRenderer.color = Color.white;
            EnsureBombCollider();
            EnsureBombGlow(bombSprite);
        }

        private void EnsureBombGlow(Sprite bombSprite)
        {
            if (bombSprite == null)
                return;

            if (_glowRenderer == null)
            {
                var existing = transform.Find(BombGlowChildName);
                var glowGo = existing != null ? existing.gameObject : new GameObject(BombGlowChildName);
                glowGo.transform.SetParent(transform, false);
                glowGo.transform.localPosition = Vector3.zero;
                glowGo.transform.localRotation = Quaternion.identity;

                _glowRenderer = glowGo.GetComponent<SpriteRenderer>();
                if (_glowRenderer == null)
                    _glowRenderer = glowGo.AddComponent<SpriteRenderer>();
            }

            _glowRenderer.sprite = bombSprite;
            _glowRenderer.color = glowColor;
            _glowRenderer.sortingOrder = _spriteRenderer.sortingOrder - 1;
            _glowRenderer.transform.localScale = Vector3.one * glowWidth;
            _glowRenderer.enabled = true;
        }

        private void RemoveBombGlow()
        {
            if (_glowRenderer != null)
            {
                _glowRenderer.enabled = false;
                return;
            }

            var existing = transform.Find(BombGlowChildName);
            if (existing != null)
            {
                var sr = existing.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.enabled = false;
            }
        }

        private void EnsureGemCollider()
        {
            if (TryGetComponent(out CircleCollider2D circle))
                Destroy(circle);

            var box = GetComponent<BoxCollider2D>();
            if (box == null)
                box = gameObject.AddComponent<BoxCollider2D>();

            box.enabled = true;
            _collider = box;
        }

        private void EnsureBombCollider()
        {
            if (TryGetComponent(out BoxCollider2D box))
                box.enabled = false;

            var circle = GetComponent<CircleCollider2D>();
            if (circle == null)
                circle = gameObject.AddComponent<CircleCollider2D>();

            circle.enabled = true;
            circle.isTrigger = false;
            _collider = circle;
        }

        public void OnTapped()
        {
            if (_isDestroying)
                return;

            GameManager.Instance?.OnBlockClicked(this);
        }

        public void PlayDestroyEffect()
        {
            if (_isDestroying)
                return;

            _isDestroying = true;
            _breath?.Stop();
            if (_collider != null)
                _collider.enabled = false;

            if (TryGetComponent(out BlockFall fall))
                fall.enabled = false;

            var particleColor = isBomb ? glowColor : BlockColor;
            PopParticleEffect.Play(transform.position, particleColor);

            if (explodeParticles != null)
            {
                var main = explodeParticles.main;
                main.startColor = particleColor;
                explodeParticles.Play();
            }

            StartCoroutine(ScaleAndDestroy());
        }

        private IEnumerator SpawnScaleIn(float targetSize)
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

        private IEnumerator ScaleAndDestroy()
        {
            float elapsed = 0f;
            Vector3 startScale = transform.localScale;
            Color startGlowColor = _glowRenderer != null ? _glowRenderer.color : glowColor;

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

                if (_glowRenderer != null && _glowRenderer.enabled)
                {
                    Color c = startGlowColor;
                    c.a = startGlowColor.a * (1f - t);
                    _glowRenderer.color = c;
                }

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
