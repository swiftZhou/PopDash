using System.Collections;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Pop particles on correct taps and sprite explosion on bomb hits.
    /// </summary>
    public class PopParticleEffect : MonoBehaviour
    {
        private const string ExplosionPath = "explosion";

        public static PopParticleEffect Instance { get; private set; }

        [SerializeField] public Sprite explosionSprite;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            LoadExplosionSprite();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public static PopParticleEffect EnsureInstance()
        {
            if (Instance != null)
                return Instance;

            var go = new GameObject("PopParticleEffect");
            return go.AddComponent<PopParticleEffect>();
        }

        private void LoadExplosionSprite()
        {
            if (explosionSprite == null)
                explosionSprite = Resources.Load<Sprite>(ExplosionPath);

            if (explosionSprite == null)
                Debug.LogWarning($"[PopParticleEffect] Missing Resources/{ExplosionPath}.png");
        }

        /// <summary>Correct-tap color burst (static entry for Block).</summary>
        public static void Play(Vector3 worldPosition, Color color)
        {
            EnsureInstance().PlayPop(worldPosition, color);
        }

        public void PlayPop(Vector3 worldPosition, Color color)
        {
            var go = new GameObject("PopFX");
            go.transform.position = worldPosition;

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 0.35f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = color;
            main.gravityModifier = 1.2f;
            main.maxParticles = 24;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;

            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 16) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));

            ps.Play();
            Destroy(go, 1f);
        }

        public void PlayExplosion(Vector3 position)
        {
            LoadExplosionSprite();
            if (explosionSprite == null)
                return;

            StartCoroutine(ExplosionRoutine(position));
        }

        private IEnumerator ExplosionRoutine(Vector3 position)
        {
            var go = new GameObject("Explosion");
            go.transform.position = position;

            var spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = explosionSprite;
            spriteRenderer.color = Color.white;
            spriteRenderer.sortingOrder = 100;

            const float expandDuration = 0.15f;
            const float holdDuration = 0.1f;
            const float fadeDuration = 0.25f;
            const float maxScale = 1.5f;
            const float fadeEndScale = 1.2f;

            go.transform.localScale = Vector3.zero;

            float elapsed = 0f;
            while (elapsed < expandDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / expandDuration);
                go.transform.localScale = Vector3.one * Mathf.Lerp(0f, maxScale, t);
                yield return null;
            }

            go.transform.localScale = Vector3.one * maxScale;

            elapsed = 0f;
            while (elapsed < holdDuration)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fadeDuration);
                go.transform.localScale = Vector3.one * Mathf.Lerp(maxScale, fadeEndScale, t);

                var c = spriteRenderer.color;
                c.a = Mathf.Lerp(1f, 0f, t);
                spriteRenderer.color = c;
                yield return null;
            }

            Destroy(go);
        }
    }
}
