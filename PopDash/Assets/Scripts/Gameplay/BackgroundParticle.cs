using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Slow floating light motes over the Neon Crystal background (deep-sea / nebula feel).
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class BackgroundParticle : MonoBehaviour
    {
        [SerializeField] private int maxParticles = 48;
        [SerializeField] private float driftSpeed = 0.18f;

        private ParticleSystem _ps;

        private void Awake()
        {
            _ps = GetComponent<ParticleSystem>();
            Configure();
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += OnGameStateChanged;
                OnGameStateChanged(GameManager.Instance.State);
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnGameStateChanged;
        }

        private void OnGameStateChanged(GameState state)
        {
            if (_ps == null)
                return;

            if (state == GameState.Ready || state == GameState.GameOver)
                _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            else if (!_ps.isPlaying)
                _ps.Play();
        }

        private void Configure()
        {
            var main = _ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(12f, 22f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(driftSpeed * 0.4f, driftSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.14f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.75f, 0.85f, 1f, 0.35f),
                new Color(0.85f, 0.65f, 1f, 0.55f));
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0f;

            var emission = _ps.emission;
            emission.rateOverTime = maxParticles / 14f;

            var shape = _ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(22f, 14f, 0.1f);

            var velocity = _ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            // All axes must use the same MinMaxCurve mode (TwoConstants).
            velocity.x = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
            velocity.y = new ParticleSystem.MinMaxCurve(-0.02f, 0.04f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var sizeOverLife = _ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(
                1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 1f));

            var colorOverLife = _ps.colorOverLifetime;
            colorOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(Color.white, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(0.55f, 0.25f),
                    new GradientAlphaKey(0.45f, 0.75f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLife.color = grad;

            var renderer = _ps.GetComponent<ParticleSystemRenderer>();
            renderer.sortingOrder = -50;
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
                         ?? Shader.Find("Particles/Standard Unlit")
                         ?? Shader.Find("Mobile/Particles/Additive");
            if (shader != null)
            {
                renderer.material = new Material(shader);
                renderer.material.mainTexture = NeonCrystalSprites.ParticleDot.texture;
            }
        }
    }
}
