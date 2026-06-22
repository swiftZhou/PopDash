using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Next-target HUD: AI crystal sprites, single or dual mode.
    /// </summary>
    public class NextColorHintView : MonoBehaviour
    {
        private TextMeshProUGUI _labelText;
        private TextMeshProUGUI _colorNameText;
        private TextMeshProUGUI _arrowText;
        private Image _crystalImage;
        private Image _crystalGlow;
        private Image _secondCrystalImage;
        private Image _secondCrystalGlow;
        private Image _accentLine;
        private RectTransform _crystalRect;
        private RectTransform _secondCrystalRect;
        private float _pulsePhase;
        private bool _isDualMode;
        private int _dualStep;
        private int _primaryIndex;
        private int _secondaryIndex = -1;

        public void Build(
            TextMeshProUGUI labelText,
            TextMeshProUGUI colorNameText,
            TextMeshProUGUI arrowText,
            Image crystalGlow,
            Image crystalImage,
            Image secondCrystalGlow,
            Image secondCrystalImage,
            Image accentLine)
        {
            _labelText = labelText;
            _colorNameText = colorNameText;
            _arrowText = arrowText;
            _crystalGlow = crystalGlow;
            _crystalImage = crystalImage;
            _secondCrystalGlow = secondCrystalGlow;
            _secondCrystalImage = secondCrystalImage;
            _accentLine = accentLine;
            _crystalRect = crystalImage != null ? crystalImage.rectTransform : null;
            _secondCrystalRect = secondCrystalImage != null ? secondCrystalImage.rectTransform : null;

            EnsureGemSprites();

            if (_labelText != null)
            {
                NeonCrystalUI.StyleText(_labelText, 22, GameTheme.MutedText);
                _labelText.text = UITexts.NextLabel;
                _labelText.characterSpacing = 8f;
            }

            if (_arrowText != null)
            {
                NeonCrystalUI.StyleText(_arrowText, 36, GameTheme.BodyText, titleGlow: true);
                _arrowText.text = "→";
                _arrowText.gameObject.SetActive(false);
            }

            if (_colorNameText != null)
                NeonCrystalUI.StyleText(_colorNameText, 48, GameColors.Pink, titleGlow: true, glowColor: GameColors.Pink);

            SetSingleTarget(GameColors.Pink, UITexts.ColorName(0));
        }

        private void OnEnable()
        {
            GameColors.OnThemeChanged += HandleThemeChanged;
        }

        private void OnDisable()
        {
            GameColors.OnThemeChanged -= HandleThemeChanged;
        }

        private void HandleThemeChanged()
        {
            if (_isDualMode && _secondaryIndex >= 0)
                SetDualTarget(
                    GameColors.GetColor(_primaryIndex),
                    GameColors.GetColor(_secondaryIndex),
                    _dualStep,
                    UITexts.ColorName(_primaryIndex),
                    UITexts.ColorName(_secondaryIndex));
            else
                SetSingleTarget(GameColors.GetColor(_primaryIndex), UITexts.ColorName(_primaryIndex));
        }

        public void SetSingleTarget(Color color, string colorName)
        {
            _isDualMode = false;
            _dualStep = 0;
            _secondaryIndex = -1;
            _primaryIndex = GameColors.IndexOf(color);
            SetDualElementsVisible(false);

            if (_labelText != null)
                _labelText.text = UITexts.NextLabel;

            if (_colorNameText != null)
            {
                _colorNameText.enableWordWrapping = false;
                _colorNameText.fontSize = 48;
                _colorNameText.text = colorName.ToUpperInvariant();
                NeonCrystalUI.SetTextGlowColor(_colorNameText, color);
            }

            ApplyCrystalVisual(_crystalImage, _crystalGlow, _primaryIndex, 1f);
            CenterSingleCrystal();

            if (_accentLine != null)
                _accentLine.color = new Color(color.r, color.g, color.b, 0.9f);
        }

        public void SetDualTarget(Color first, Color second, int activeStep, string firstName, string secondName)
        {
            _isDualMode = true;
            _dualStep = activeStep;
            _primaryIndex = GameColors.IndexOf(first);
            _secondaryIndex = GameColors.IndexOf(second);

            if (_labelText != null)
                _labelText.text = UITexts.DualModeLabel;

            SetDualElementsVisible(true);

            if (_colorNameText != null)
            {
                _colorNameText.enableWordWrapping = false;
                _colorNameText.fontSize = 40;
                _colorNameText.text =
                    $"{firstName.ToUpperInvariant()}\u00A0→\u00A0{secondName.ToUpperInvariant()}";
                NeonCrystalUI.SetTextGlowColor(_colorNameText, activeStep == 0 ? first : second);
            }

            ApplyCrystalVisual(_crystalImage, _crystalGlow, _primaryIndex, activeStep == 0 ? 1f : 0.45f);
            ApplyCrystalVisual(_secondCrystalImage, _secondCrystalGlow, _secondaryIndex, activeStep == 1 ? 1f : 0.45f);

            if (_crystalRect != null)
                _crystalRect.anchoredPosition = new Vector2(-78f, -52f);
            if (_crystalGlow != null)
                _crystalGlow.rectTransform.anchoredPosition = new Vector2(-78f, -52f);

            if (_accentLine != null)
            {
                var accent = activeStep == 0 ? first : second;
                _accentLine.color = new Color(accent.r, accent.g, accent.b, 0.9f);
            }
        }

        private void SetDualElementsVisible(bool visible)
        {
            if (_arrowText != null)
                _arrowText.gameObject.SetActive(visible);

            if (_secondCrystalImage != null)
                _secondCrystalImage.gameObject.SetActive(visible);

            if (_secondCrystalGlow != null)
                _secondCrystalGlow.gameObject.SetActive(visible);
        }

        private void CenterSingleCrystal()
        {
            if (_crystalRect != null)
                _crystalRect.anchoredPosition = new Vector2(0f, -52f);

            if (_crystalGlow != null)
                _crystalGlow.rectTransform.anchoredPosition = new Vector2(0f, -52f);
        }

        private void EnsureGemSprites()
        {
            if (_crystalImage != null)
                _crystalImage.sprite = GameColors.LoadCrystalSprite(_primaryIndex >= 0 ? _primaryIndex : 0);
            if (_secondCrystalImage != null && _secondaryIndex >= 0)
                _secondCrystalImage.sprite = GameColors.LoadCrystalSprite(_secondaryIndex);
        }

        private static void ApplyCrystalVisual(Image crystal, Image glow, int colorIndex, float alphaScale)
        {
            if (crystal != null)
            {
                crystal.sprite = GameColors.LoadCrystalSprite(colorIndex);
                crystal.color = new Color(1f, 1f, 1f, alphaScale);
            }

            if (glow != null)
                glow.color = GetGlowTint(colorIndex, alphaScale);
        }

        private static Color GetGlowTint(int colorIndex, float alphaScale)
        {
            var c = GameColors.GetColor(colorIndex);
            return new Color(c.r, c.g, c.b, 0.42f * alphaScale);
        }

        private void Update()
        {
            if (_crystalRect == null)
                return;

            _pulsePhase += Time.deltaTime * 2.8f;
            var pulse = 1f + Mathf.Sin(_pulsePhase) * 0.05f;

            if (_isDualMode)
            {
                var firstScale = _dualStep == 0 ? pulse : 1f;
                var secondScale = _dualStep == 1 ? pulse : 1f;
                _crystalRect.localScale = Vector3.one * firstScale;
                if (_secondCrystalRect != null)
                    _secondCrystalRect.localScale = Vector3.one * secondScale;
            }
            else
            {
                _crystalRect.localScale = Vector3.one * pulse;
            }
        }
    }
}
