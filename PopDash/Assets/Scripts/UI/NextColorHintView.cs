using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Frameless next-target HUD: small label + hero gem + glowing color name + accent line.
    /// </summary>
    public class NextColorHintView : MonoBehaviour
    {
        private TextMeshProUGUI _colorNameText;
        private Image _crystalImage;
        private Image _crystalGlow;
        private Image _accentLine;
        private RectTransform _crystalRect;
        private float _pulsePhase;

        public void Build(TextMeshProUGUI labelText, TextMeshProUGUI colorNameText,
            Image crystalGlow, Image crystalImage, Image accentLine)
        {
            _colorNameText = colorNameText;
            _crystalGlow = crystalGlow;
            _crystalImage = crystalImage;
            _accentLine = accentLine;
            _crystalRect = crystalImage != null ? crystalImage.rectTransform : null;

            if (labelText != null)
            {
                NeonCrystalUI.StyleText(labelText, 22, GameTheme.MutedText);
                labelText.text = UITexts.NextLabel;
                labelText.characterSpacing = 8f;
            }

            if (_colorNameText != null)
                NeonCrystalUI.StyleText(_colorNameText, 52, GameColors.Pink, titleGlow: true, glowColor: GameColors.Pink);

            SetTarget(GameColors.Pink, UITexts.ColorName(0));
        }

        public void SetTarget(Color color, string colorName)
        {
            if (_colorNameText != null)
            {
                _colorNameText.text = colorName.ToUpperInvariant();
                NeonCrystalUI.SetTextGlowColor(_colorNameText, color);
            }

            if (_crystalImage != null)
            {
                var index = NeonCrystalSprites.IndexOfBlockColor(color);
                _crystalImage.sprite = NeonCrystalSprites.GetCrystalSprite(index);
                _crystalImage.color = Color.white;
            }

            if (_crystalGlow != null)
                _crystalGlow.color = new Color(color.r, color.g, color.b, 0.42f);

            if (_accentLine != null)
                _accentLine.color = new Color(color.r, color.g, color.b, 0.9f);
        }

        private void Update()
        {
            if (_crystalRect == null)
                return;

            _pulsePhase += Time.deltaTime * 2.8f;
            var scale = 1f + Mathf.Sin(_pulsePhase) * 0.05f;
            _crystalRect.localScale = Vector3.one * scale;
        }
    }
}
