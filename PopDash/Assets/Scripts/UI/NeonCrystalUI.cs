using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Neon Crystal UI helpers: glass panels, glowing TMP, capsule buttons.
    /// </summary>
    public static class NeonCrystalUI
    {
        private static TMP_FontAsset _font;

        public static TMP_FontAsset Font =>
            _font ??= Resources.Load<TMP_FontAsset>("Fonts/Poppins-Bold SDF")
                  ?? Resources.Load<TMP_FontAsset>("Fonts/Poppins-SemiBold SDF");

        public static Image ApplyGlassPanel(GameObject go, bool raycast = true, bool useSprite = true)
        {
            var image = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            if (useSprite)
            {
                image.sprite = NeonCrystalSprites.GlassPanel;
                image.color = Color.white;
            }
            else
            {
                image.sprite = null;
                image.color = GameTheme.GlassFill;
            }

            image.type = Image.Type.Simple;
            image.raycastTarget = raycast;
            return image;
        }

        public static TextMeshProUGUI StyleText(TextMeshProUGUI text, int fontSize, Color color,
            bool titleGlow = false, Color? glowColor = null)
        {
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.richText = true;

            if (Font != null)
                text.font = Font;

            if (titleGlow)
                ApplyGlow(text, glowColor ?? GameTheme.Primary, outline: 0.22f, faceDilate: 0.12f);
            else
                ApplyGlow(text, glowColor ?? color, outline: 0.12f, faceDilate: 0.05f);

            return text;
        }

        public static void ApplyGlow(TextMeshProUGUI text, Color glowColor, float outline = 0.15f, float faceDilate = 0.08f)
        {
            text.enableVertexGradient = false;
            text.outlineWidth = outline;
            text.outlineColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0.45f);

            var mat = text.fontMaterial;
            if (mat.HasProperty(ShaderUtilities.ID_FaceDilate))
                mat.SetFloat(ShaderUtilities.ID_FaceDilate, faceDilate);
        }

        public static void SetTextGlowColor(TextMeshProUGUI text, Color glowColor)
        {
            if (text == null)
                return;

            text.color = Color.white;
            ApplyGlow(text, glowColor, outline: 0.18f, faceDilate: 0.1f);
        }

        public static Button CreateCapsuleButton(Transform parent, string name, string label,
            Vector2 anchoredPos, Vector2 size, bool anchorTop = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<Image>();
            image.sprite = NeonCrystalSprites.CapsuleButton;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1f;
            image.color = Color.white;

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
            colors.pressedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.targetGraphic = image;

            var rect = go.GetComponent<RectTransform>();
            if (anchorTop)
            {
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
            }
            else
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
            }

            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            StyleText(text, anchorTop ? 28 : 38, GameTheme.TextPrimary);
            text.text = label;

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            go.AddComponent<UIButtonPress>();
            return button;
        }

        public static GameObject CreateGlassPanel(Transform parent, string name, bool transparent = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.sprite = null;
            image.color = transparent ? Color.clear : GameTheme.GlassFill;
            image.raycastTarget = !transparent;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return go;
        }
    }
}
