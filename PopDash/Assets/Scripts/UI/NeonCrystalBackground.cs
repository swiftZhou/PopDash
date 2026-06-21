using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Midnight blue-purple radial gradient + floating particles behind gameplay.
    /// </summary>
    public class NeonCrystalBackground : MonoBehaviour
    {
        private static NeonCrystalBackground _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoCreate()
        {
            if (_instance != null || Camera.main == null)
                return;

            if (FindObjectOfType<NeonCrystalBackground>() != null)
                return;

            var go = new GameObject("NeonCrystalBackground");
            go.AddComponent<NeonCrystalBackground>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            Build();
        }

        private void Build()
        {
            GameTheme.ApplyCameraBackground(Camera.main);

            var gradientGo = new GameObject("Gradient");
            gradientGo.transform.SetParent(transform, false);
            gradientGo.transform.position = new Vector3(0f, 0f, 10f);

            var sr = gradientGo.AddComponent<SpriteRenderer>();
            sr.sprite = NeonCrystalSprites.RadialGradientBackground;
            sr.sortingOrder = -100;
            sr.drawMode = SpriteDrawMode.Simple;
            FitToCamera(sr);

            var particlesGo = new GameObject("FloatingMotes");
            particlesGo.transform.SetParent(transform, false);
            particlesGo.transform.localPosition = Vector3.zero;
            particlesGo.AddComponent<ParticleSystem>();
            particlesGo.AddComponent<BackgroundParticle>();
        }

        private void FitToCamera(SpriteRenderer sr)
        {
            var cam = Camera.main;
            if (cam == null || sr.sprite == null)
                return;

            var height = cam.orthographicSize * 2f;
            var width = height * cam.aspect;
            var spriteSize = sr.sprite.bounds.size;
            sr.transform.localScale = new Vector3(
                width / spriteSize.x * 1.15f,
                height / spriteSize.y * 1.15f,
                1f);
        }

        private void LateUpdate()
        {
            if (Camera.main == null)
                return;

            transform.position = Camera.main.transform.position + new Vector3(0f, 0f, 10f);
        }
    }
}
