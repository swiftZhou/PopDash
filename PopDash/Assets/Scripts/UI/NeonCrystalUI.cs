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
                image.type = Image.Type.Sliced;
                image.color = Color.white;
            }
            else
            {
                image.sprite = null;
                image.color = GameTheme.GlassFill;
                image.type = Image.Type.Simple;
            }

            image.raycastTarget = raycast;
            return image;
        }

        public static Image ApplyModalPanel(GameObject go, int widthPx, int heightPx, float alpha = 1f)
        {
            var image = go.GetComponent<UIRoundedImage>() ?? go.AddComponent<UIRoundedImage>();
            ApplyExactSizeSprite(image, NeonCrystalSprites.GetModalPanel(widthPx, heightPx), new Vector2(widthPx, heightPx),
                radiusRatio: 0.1f, cornerRadiusPx: GameTheme.ModalCornerRadius);
            var fill = GameTheme.ModalPanelFill;
            fill.a = alpha;
            image.color = fill;
            image.raycastTarget = true;
            return image;
        }

        private static void ApplyExactSizeSprite(UIRoundedImage image, Sprite sprite, Vector2 size, float radiusRatio, float cornerRadiusPx = -1f)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            image.pixelsPerUnitMultiplier = 1f;
            image.color = Color.white;
            image.RadiusRatio = radiusRatio;
            image.CornerRadiusPixels = cornerRadiusPx;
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

        /// <summary>Strong pink neon halo for the main menu title.</summary>
        public static void ApplyTitleNeonGlow(TextMeshProUGUI text, Color glowColor)
        {
            if (text == null)
                return;

            text.color = GameTheme.TextPrimary;
            text.outlineWidth = 0.18f;
            text.outlineColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0.8f);

            var mat = new Material(text.fontSharedMaterial);
            text.fontMaterial = mat;
            mat.EnableKeyword("GLOW_ON");
            if (mat.HasProperty(ShaderUtilities.ID_GlowColor))
                mat.SetColor(ShaderUtilities.ID_GlowColor, glowColor);
            if (mat.HasProperty(ShaderUtilities.ID_GlowPower))
                mat.SetFloat(ShaderUtilities.ID_GlowPower, 0.5f);
            if (mat.HasProperty(ShaderUtilities.ID_GlowOuter))
                mat.SetFloat(ShaderUtilities.ID_GlowOuter, 0.3f);
            if (mat.HasProperty(ShaderUtilities.ID_FaceDilate))
                mat.SetFloat(ShaderUtilities.ID_FaceDilate, 0.12f);
        }

        /// <summary>Flat secondary copy — no outline glow.</summary>
        public static TextMeshProUGUI StyleMutedMenuText(TextMeshProUGUI text, int fontSize, Color color)
        {
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.richText = true;
            text.outlineWidth = 0f;

            if (Font != null)
                text.font = Font;

            return text;
        }

        /// <summary>Rich-text best score on the start screen.</summary>
        public static TextMeshProUGUI StyleBestScoreText(TextMeshProUGUI text, int fontSize)
        {
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.richText = true;
            text.outlineWidth = 0f;

            if (Font != null)
                text.font = Font;

            return text;
        }

        public static void ApplySettingsPurchaseButtonVisual(Button button, Vector2 size, bool purchased,
            string price, int fontSize = 32)
        {
            if (button == null)
                return;

            var widthPx = Mathf.RoundToInt(size.x);
            var heightPx = Mathf.RoundToInt(size.y);
            var rect = button.GetComponent<RectTransform>();
            if (rect != null)
                rect.sizeDelta = size;

            var image = button.GetComponent<UIRoundedImage>();
            if (image != null)
            {
                var sprite = purchased
                    ? NeonCrystalSprites.GetModalSecondaryButton(widthPx, heightPx)
                    : NeonCrystalSprites.GetCapsuleButton(widthPx, heightPx);
                ApplyExactSizeSprite(image, sprite, size, radiusRatio: 0.5f);
                image.color = Color.white;
            }

            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.fontSize = fontSize;
                label.fontStyle = FontStyles.Bold;
                label.richText = false;
                if (purchased)
                {
                    label.text = UITexts.PurchasedWithPrice(price);
                    StyleMutedMenuText(label, fontSize, GameTheme.TextPrimary);
                }
                else
                {
                    label.text = UITexts.RemoveAds;
                    StyleText(label, fontSize, GameTheme.TextPrimary, titleGlow: false);
                }
            }

            button.interactable = !purchased;
        }

        public static TextMeshProUGUI StyleSettingsBodyText(TextMeshProUGUI text, int fontSize)
        {
            text.fontSize = fontSize;
            text.color = GameTheme.TextPrimary;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Normal;
            text.richText = false;
            text.outlineWidth = 0f;

            if (Font != null)
                text.font = Font;

            return text;
        }

        public static TextMeshProUGUI StyleSettingsPriceText(TextMeshProUGUI text, int fontSize)
        {
            text.fontSize = fontSize;
            text.color = GameTheme.TextPrimary;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.richText = false;
            text.outlineWidth = 0f;

            if (Font != null)
                text.font = Font;

            return text;
        }

        public static Button CreateGameOverSecondaryButton(Transform parent, string name, string label,
            Vector2 anchoredPos, Vector2 size, int fontSize = 32)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<UIRoundedImage>();
            var buttonWidth = Mathf.RoundToInt(size.x);
            var buttonHeight = Mathf.RoundToInt(size.y);
            ApplyExactSizeSprite(image, NeonCrystalSprites.GetGameOverSecondaryButton(buttonWidth, buttonHeight), size, radiusRatio: 0.5f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.targetGraphic = image;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            StyleText(text, fontSize, GameTheme.TextPrimary, titleGlow: false);
            text.outlineWidth = 0f;
            text.text = label;

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            go.AddComponent<UIButtonPress>();
            return button;
        }

        public static Button CreateDimActionButton(Transform parent, string name, string label,
            Vector2 anchoredPos, Vector2 size, int fontSize = 28)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<UIRoundedImage>();
            var buttonWidth = Mathf.RoundToInt(size.x);
            var buttonHeight = Mathf.RoundToInt(size.y);
            ApplyExactSizeSprite(image, NeonCrystalSprites.GetDimActionButton(buttonWidth, buttonHeight), size, radiusRatio: 0.5f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
            colors.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.targetGraphic = image;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            StyleText(text, fontSize, GameTheme.TextPrimary, titleGlow: false);
            text.outlineWidth = 0f;
            text.text = label;

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            go.AddComponent<UIButtonPress>();
            return button;
        }

        public static void ApplyRemoveAdsButtonVisual(Button button, Vector2 size, bool purchased, string labelText, int fontSize = 32)
        {
            if (button == null)
                return;

            var widthPx = Mathf.RoundToInt(size.x);
            var heightPx = Mathf.RoundToInt(size.y);
            var image = button.GetComponent<UIRoundedImage>();
            if (image != null)
            {
                var sprite = purchased
                    ? NeonCrystalSprites.GetSuccessButton(widthPx, heightPx)
                    : NeonCrystalSprites.GetCapsuleButton(widthPx, heightPx);
                ApplyExactSizeSprite(image, sprite, size, radiusRatio: 0.5f);
                image.color = Color.white;
            }

            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = purchased ? UITexts.PurchasedCelebration : labelText;
                label.fontSize = fontSize;
                label.fontStyle = FontStyles.Bold;
                if (purchased)
                    StyleMutedMenuText(label, fontSize, GameTheme.TextPrimary);
                else
                    StyleText(label, fontSize, GameTheme.TextPrimary, titleGlow: false);
            }

            button.interactable = !purchased;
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

            var image = go.AddComponent<UIRoundedImage>();
            var buttonWidth = Mathf.RoundToInt(size.x);
            var buttonHeight = Mathf.RoundToInt(size.y);
            ApplyExactSizeSprite(image, NeonCrystalSprites.GetCapsuleButton(buttonWidth, buttonHeight), size, radiusRatio: 0.5f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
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

        public static Button CreateModalSecondaryButton(Transform parent, string name, string label,
            Vector2 anchoredPos, Vector2 size, int fontSize = 30)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<UIRoundedImage>();
            var buttonWidth = Mathf.RoundToInt(size.x);
            var buttonHeight = Mathf.RoundToInt(size.y);
            ApplyExactSizeSprite(image, NeonCrystalSprites.GetModalSecondaryButton(buttonWidth, buttonHeight), size, radiusRatio: 0.5f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.targetGraphic = image;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            StyleText(text, fontSize, GameTheme.MenuHintText, titleGlow: false);
            text.text = label;

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            go.AddComponent<UIButtonPress>();
            return button;
        }

        public static Button CreateGhostCapsuleButton(Transform parent, string name, string label,
            Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<UIRoundedImage>();
            var buttonWidth = Mathf.RoundToInt(size.x);
            var buttonHeight = Mathf.RoundToInt(size.y);
            ApplyExactSizeSprite(image, NeonCrystalSprites.GetGhostButton(buttonWidth, buttonHeight), size, radiusRatio: 0.5f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.targetGraphic = image;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            StyleText(text, 30, GameTheme.MutedText);
            text.text = label;

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            go.AddComponent<UIButtonPress>();
            return button;
        }

        public static Button CreateOutlineCapsuleButton(Transform parent, string name, string label,
            Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<UIRoundedImage>();
            var buttonWidth = Mathf.RoundToInt(size.x);
            var buttonHeight = Mathf.RoundToInt(size.y);
            ApplyExactSizeSprite(image, NeonCrystalSprites.GetModalOutlineButton(buttonWidth, buttonHeight), size, radiusRatio: 0.5f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.targetGraphic = image;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            StyleText(text, 30, GameTheme.BodyText);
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
