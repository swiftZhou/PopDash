using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Procedural sprites for Neon Crystal style (runtime fallbacks + shared UI shapes).
    /// Replace crystal sprites in Resources/Crystals/ with AI art when ready.
    /// </summary>
    public static class NeonCrystalSprites
    {
        private static Sprite _glassPanel;
        private static Sprite _capsuleButton;
        private static Sprite _radialGradientBg;
        private static Sprite _particleDot;
        private static readonly Sprite[] _crystalCache = new Sprite[4];

        private static readonly string[] CrystalResourceNames =
        {
            "Crystals/pink_crystal",
            "Crystals/blue_crystal",
            "Crystals/yellow_crystal",
            "Crystals/green_crystal"
        };

        public static Sprite GlassPanel => _glassPanel ??= CreateRoundedRect(128, 128, 24, GlassPanelPixel);
        public static Sprite CapsuleButton => _capsuleButton ??= CreateRoundedRect(256, 80, 40, CapsulePixel);
        public static Sprite ParticleDot => _particleDot ??= CreateCircle(32, 0.55f);

        public static Sprite RadialGradientBackground =>
            _radialGradientBg ??= CreateRadialGradient(512, 512, GameTheme.GradientCenter, GameTheme.GradientEdge);

        public static void ClearCrystalCache()
        {
            for (var i = 0; i < _crystalCache.Length; i++)
                _crystalCache[i] = null;
        }

        public static Sprite GetCrystalSprite(int colorIndex)
        {
            colorIndex = Mathf.Clamp(colorIndex, 0, 3);
            if (_crystalCache[colorIndex] != null)
                return _crystalCache[colorIndex];

            var loaded = Resources.Load<Sprite>(CrystalResourceNames[colorIndex]);
            _crystalCache[colorIndex] = loaded != null
                ? loaded
                : CreateCrystalSprite(GameTheme.ActiveBlockColors[colorIndex]);
            return _crystalCache[colorIndex];
        }

        public static int IndexOfBlockColor(Color color)
        {
            var palette = GameTheme.ActiveBlockColors;
            var best = 0;
            var bestDist = float.MaxValue;
            for (var i = 0; i < palette.Length; i++)
            {
                var d = ColorDistance(color, palette[i]);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }
            return best;
        }

        private static float ColorDistance(Color a, Color b)
        {
            var dr = a.r - b.r;
            var dg = a.g - b.g;
            var db = a.b - b.b;
            return dr * dr + dg * dg + db * db;
        }

        private static Color GlassPanelPixel(int x, int y, int w, int h, float radiusNorm)
        {
            var inside = InsideRoundedRect(x, y, w, h, w * radiusNorm);
            if (!inside)
                return Color.clear;

            var border = InsideRoundedRect(x, y, w, h, w * radiusNorm)
                         && !InsideRoundedRect(x + 1, y + 1, w - 2, h - 2, w * radiusNorm - 1f);
            if (border)
                return new Color(1f, 1f, 1f, 0.35f);

            return new Color(1f, 1f, 1f, 0.15f);
        }

        private static Color CapsulePixel(int x, int y, int w, int h, float radiusNorm)
        {
            var inside = InsideRoundedRect(x, y, w, h, h * 0.5f);
            if (!inside)
                return Color.clear;

            var t = (float)y / h;
            var grad = Color.Lerp(GameTheme.ButtonGradientStart, GameTheme.ButtonGradientEnd, t);
            grad.a = 0.95f;
            return grad;
        }

        private static Sprite CreateCrystalSprite(Color baseColor)
        {
            const int size = 128;
            const float corner = 22f;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var highlight = new Color(1f, 1f, 1f, 0.65f);
            var edgeGlow = baseColor;
            edgeGlow.a = 0.85f;
            var core = baseColor;
            core.a = 0.72f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    if (!InsideRoundedRect(x, y, size, size, corner))
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    var nx = (x - size * 0.5f) / (size * 0.5f);
                    var ny = (y - size * 0.5f) / (size * 0.5f);
                    var dist = Mathf.Sqrt(nx * nx + ny * ny);
                    var edge = Mathf.SmoothStep(0.95f, 0.55f, dist);
                    var c = Color.Lerp(edgeGlow, core, edge);

                    // Inner glow rim
                    if (dist > 0.78f)
                        c = Color.Lerp(c, edgeGlow * 1.2f, (dist - 0.78f) / 0.22f);

                    // Top-right glass highlight
                    var hl = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y), new Vector2(size * 0.72f, size * 0.72f)) / 28f);
                    c = Color.Lerp(c, highlight, hl * 0.55f);

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
        }

        private static Sprite CreateRadialGradient(int w, int h, Color center, Color edge)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var cx = w * 0.5f;
            var cy = h * 0.35f;
            var maxR = Mathf.Max(w, h) * 0.75f;

            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                {
                    var t = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) / maxR;
                    t = Mathf.Clamp01(t);
                    tex.SetPixel(x, y, Color.Lerp(center, edge, t * t));
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateCircle(int size, float alpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear
            };
            var r = size * 0.5f;
            var center = new Vector2(r, r);
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var d = Vector2.Distance(new Vector2(x, y), center) / r;
                    var a = Mathf.Clamp01(1f - d);
                    a = a * a * alpha;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateRoundedRect(int w, int h, float radius, System.Func<int, int, int, int, float, Color> pixelFn)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var rn = radius / w;
            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                    tex.SetPixel(x, y, pixelFn(x, y, w, h, rn));
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        private static bool InsideRoundedRect(int x, int y, int w, int h, float radius)
        {
            radius = Mathf.Min(radius, w * 0.5f, h * 0.5f);
            if (x < radius && y < radius)
                return Vector2.Distance(new Vector2(x, y), new Vector2(radius, radius)) <= radius;
            if (x >= w - radius && y < radius)
                return Vector2.Distance(new Vector2(x, y), new Vector2(w - radius, radius)) <= radius;
            if (x < radius && y >= h - radius)
                return Vector2.Distance(new Vector2(x, y), new Vector2(radius, h - radius)) <= radius;
            if (x >= w - radius && y >= h - radius)
                return Vector2.Distance(new Vector2(x, y), new Vector2(w - radius, h - radius)) <= radius;
            return x >= 0 && x < w && y >= 0 && y < h;
        }
    }
}
