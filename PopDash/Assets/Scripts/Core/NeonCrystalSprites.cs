using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 运行时 UI 形状（玻璃面板、胶囊按钮、粒子点等）
    /// </summary>
    public static class NeonCrystalSprites
    {
        private static Sprite _glassPanel;
        private static readonly System.Collections.Generic.Dictionary<int, Sprite> _capsuleButtons = new();
        private static readonly System.Collections.Generic.Dictionary<int, Sprite> _successButtons = new();
        private static readonly System.Collections.Generic.Dictionary<int, Sprite> _ghostButtons = new();
        private static readonly System.Collections.Generic.Dictionary<int, Sprite> _modalPanels = new();
        private static readonly System.Collections.Generic.Dictionary<int, Sprite> _modalOutlineButtons = new();
        private static readonly System.Collections.Generic.Dictionary<int, Sprite> _dimActionButtons = new();
        private static readonly System.Collections.Generic.Dictionary<int, Sprite> _gameOverSecondaryButtons = new();
        private static Sprite _radialGradientBg;
        private static Sprite _particleDot;
        private static Sprite _solidWhite;

        public static Sprite GlassPanel =>
            _glassPanel ??= CreateRoundedRect(256, 256, 48, GlassPanelPixel, sliceBorder: 48f);

        /// <summary>Exact-size pill sprite — use Image.Type.Simple at matching sizeDelta.</summary>
        public static Sprite GetCapsuleButton(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 64, 640);
            heightPx = Mathf.Clamp(heightPx, 48, 128);
            var key = PackSizeKey(widthPx, heightPx) + 5_000_000;
            if (_capsuleButtons.TryGetValue(key, out var cached))
                return cached;

            var radius = heightPx * 0.5f;
            var sprite = CreateRoundedRect(widthPx, heightPx, radius, CapsulePixel);
            _capsuleButtons[key] = sprite;
            return sprite;
        }

        /// <summary>Green success pill for purchased / completed actions.</summary>
        public static Sprite GetSuccessButton(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 64, 640);
            heightPx = Mathf.Clamp(heightPx, 48, 128);
            var key = PackSizeKey(widthPx, heightPx) + 8_000_000;
            if (_successButtons.TryGetValue(key, out var cached))
                return cached;

            var radius = heightPx * 0.5f;
            var sprite = CreateRoundedRect(widthPx, heightPx, radius, SuccessCapsulePixel);
            _successButtons[key] = sprite;
            return sprite;
        }

        public static Sprite GetModalPanel(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 200, 720);
            heightPx = Mathf.Clamp(heightPx, 200, 800);
            var key = PackSizeKey(widthPx, heightPx) + 6_000_000;
            if (_modalPanels.TryGetValue(key, out var cached))
                return cached;

            var sprite = CreateRoundedRect(widthPx, heightPx, GameTheme.ModalCornerRadius, DarkModalPanelPixel);
            _modalPanels[key] = sprite;
            return sprite;
        }

        /// <summary>Semi-transparent dark pill for modal secondary actions.</summary>
        public static Sprite GetDimActionButton(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 64, 640);
            heightPx = Mathf.Clamp(heightPx, 48, 128);
            var key = PackSizeKey(widthPx, heightPx) + 9_000_000;
            if (_dimActionButtons.TryGetValue(key, out var cached))
                return cached;

            var radius = heightPx * 0.5f;
            var sprite = CreateRoundedRect(widthPx, heightPx, radius, DimActionButtonPixel);
            _dimActionButtons[key] = sprite;
            return sprite;
        }

        public static Sprite GetGameOverSecondaryButton(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 64, 640);
            heightPx = Mathf.Clamp(heightPx, 48, 128);
            var key = PackSizeKey(widthPx, heightPx) + 10_000_000;
            if (_gameOverSecondaryButtons.TryGetValue(key, out var cached))
                return cached;

            var radius = heightPx * 0.5f;
            var sprite = CreateRoundedRect(widthPx, heightPx, radius, GameOverSecondaryButtonPixel);
            _gameOverSecondaryButtons[key] = sprite;
            return sprite;
        }

        public static Sprite GetModalSecondaryButton(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 64, 640);
            heightPx = Mathf.Clamp(heightPx, 48, 128);
            var key = PackSizeKey(widthPx, heightPx) + 7_000_000;
            if (_modalOutlineButtons.TryGetValue(key, out var cached))
                return cached;

            var radius = heightPx * 0.5f;
            var sprite = CreateRoundedRect(widthPx, heightPx, radius, ModalSecondaryButtonPixel);
            _modalOutlineButtons[key] = sprite;
            return sprite;
        }

        public static Sprite GetModalOutlineButton(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 64, 640);
            heightPx = Mathf.Clamp(heightPx, 48, 128);
            var key = PackSizeKey(widthPx, heightPx);
            if (_modalOutlineButtons.TryGetValue(key, out var cached))
                return cached;

            var radius = heightPx * 0.5f;
            var sprite = CreateRoundedRect(widthPx, heightPx, radius, ModalOutlineButtonPixel);
            _modalOutlineButtons[key] = sprite;
            return sprite;
        }

        /// <summary>Glass-outline capsule for secondary actions.</summary>
        public static Sprite GetGhostButton(int widthPx, int heightPx)
        {
            widthPx = Mathf.Clamp(widthPx, 64, 640);
            heightPx = Mathf.Clamp(heightPx, 48, 128);
            var key = PackSizeKey(widthPx, heightPx) + 1_000_000;
            if (_ghostButtons.TryGetValue(key, out var cached))
                return cached;

            var radius = heightPx * 0.5f;
            var sprite = CreateRoundedRect(widthPx, heightPx, radius, GlassPanelPixel);
            _ghostButtons[key] = sprite;
            return sprite;
        }

        public static Sprite CapsuleButton => GetCapsuleButton(460, 72);

        public static Sprite SolidWhite =>
            _solidWhite ??= CreateSolidSprite();

        public static Sprite ParticleDot => _particleDot ??= CreateCircle(32, 0.55f);

        public static Sprite RadialGradientBackground =>
            _radialGradientBg ??= CreateRadialGradient(512, 512, GameTheme.GradientCenter, GameTheme.GradientEdge);

        public static Sprite GetCrystalSprite(int colorIndex) => GameColors.LoadCrystalSprite(colorIndex);

        public static int IndexOfBlockColor(Color color) => GameColors.IndexOf(color);

        private static int PackSizeKey(int w, int h) => w * 10000 + h;

        private const float EdgeAntiAlias = 1.75f;

        private static Color GlassPanelPixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = Mathf.Min(w * radiusNorm, h * 0.5f);
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 1f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            var c = isBorder
                ? new Color(1f, 1f, 1f, 0.35f)
                : new Color(1f, 1f, 1f, 0.15f);
            c.a *= edgeAlpha;
            return c;
        }

        private static Color DarkModalPanelPixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = Mathf.Min(w * radiusNorm, h * 0.5f);
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 1f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            var c = isBorder ? GameTheme.ModalPanelBorder : GameTheme.ModalPanelFill;
            c.a *= edgeAlpha;
            return c;
        }

        private static Color GameOverSecondaryButtonPixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = h * 0.5f;
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 1f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            var c = isBorder ? GameTheme.GameOverSecondaryBorder : GameTheme.GameOverSecondaryFill;
            c.a *= edgeAlpha;
            return c;
        }

        private static Color DimActionButtonPixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = h * 0.5f;
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 1f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            var c = isBorder ? GameTheme.ModalDimActionBorder : GameTheme.ModalDimActionFill;
            c.a *= edgeAlpha;
            return c;
        }

        private static Color ModalSecondaryButtonPixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = h * 0.5f;
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 1f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            var c = isBorder ? GameTheme.ModalSecondaryBorder : GameTheme.ModalSecondaryFill;
            c.a *= edgeAlpha;
            return c;
        }

        private static Color ModalOutlineButtonPixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = h * 0.5f;
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 2f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            var c = isBorder ? GameTheme.ModalSecondaryBorder : GameTheme.ModalSecondaryFill;
            c.a *= edgeAlpha;
            return c;
        }

        private static Color CapsulePixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = h * 0.5f;
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 1.5f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            if (isBorder)
            {
                var border = GameTheme.ButtonEdgeGlow;
                border.a *= edgeAlpha;
                return border;
            }

            var t = (float)y / h;
            var grad = Color.Lerp(GameTheme.ButtonGradientStart, GameTheme.ButtonGradientEnd, t);
            grad.a = 0.97f * edgeAlpha;
            return grad;
        }

        private static Color SuccessCapsulePixel(int x, int y, int w, int h, float radiusNorm)
        {
            var radius = h * 0.5f;
            var edgeAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w, h, radius));
            if (edgeAlpha <= 0f)
                return Color.clear;

            var innerRadius = Mathf.Max(radius - 1.5f, 1f);
            var borderAlpha = AlphaFromSdf(RoundedRectSdf(x + 0.5f, y + 0.5f, w - 2, h - 2, innerRadius));
            var isBorder = edgeAlpha > 0f && borderAlpha <= 0f;

            if (isBorder)
            {
                var border = new Color(1f, 1f, 1f, 0.35f);
                border.a *= edgeAlpha;
                return border;
            }

            var t = (float)y / h;
            var top = GameTheme.AccentSuccess;
            var bottom = Hex("#28A745");
            var grad = Color.Lerp(top, bottom, t);
            grad.a = 0.97f * edgeAlpha;
            return grad;
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }

        private static float AlphaFromSdf(float distance)
        {
            return 1f - Mathf.SmoothStep(-EdgeAntiAlias, 0f, distance);
        }

        private static float RoundedRectSdf(float x, float y, int w, int h, float radius)
        {
            radius = Mathf.Min(radius, w * 0.5f, h * 0.5f);
            var px = x - w * 0.5f;
            var py = y - h * 0.5f;
            var bx = w * 0.5f - radius;
            var by = h * 0.5f - radius;
            var qx = Mathf.Abs(px) - bx;
            var qy = Mathf.Abs(py) - by;
            var ox = Mathf.Max(qx, 0f);
            var oy = Mathf.Max(qy, 0f);
            var outside = Mathf.Sqrt(ox * ox + oy * oy);
            var inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
            return outside + inside - radius;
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

        private static Sprite CreateSolidSprite()
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            for (var y = 0; y < 4; y++)
            {
                for (var x = 0; x < 4; x++)
                    tex.SetPixel(x, y, Color.white);
            }

            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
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

        private static Sprite CreateRoundedRect(int w, int h, float radius,
            System.Func<int, int, int, int, float, Color> pixelFn, float sliceBorder = 0f)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 2
            };

            var rn = radius / w;
            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                    tex.SetPixel(x, y, pixelFn(x, y, w, h, rn));
            }

            tex.Apply(true, false);

            if (sliceBorder > 0f)
            {
                var border = new Vector4(sliceBorder, sliceBorder, sliceBorder, sliceBorder);
                var ppu = h;
                return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu, 0,
                    SpriteMeshType.FullRect, border);
            }

            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
