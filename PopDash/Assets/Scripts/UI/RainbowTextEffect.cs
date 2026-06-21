using TMPro;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// TMP 彩虹渐变流光（用于 Perfect! 等提示文字）
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class RainbowTextEffect : MonoBehaviour
    {
        [SerializeField] private float scrollSpeed = 0.65f;
        [SerializeField] private float hueOffsetPerChar = 0.12f;
        [SerializeField] private float saturation = 1f;
        [SerializeField] private float brightness = 1f;

        private TextMeshProUGUI _text;
        private bool _isActive;

        private void Awake()
        {
            _text = GetComponent<TextMeshProUGUI>();
            enabled = false;
        }

        public void SetEffectActive(bool active)
        {
            _isActive = active;
            enabled = active;

            if (!active)
                ResetColor();
        }

        private void Update()
        {
            if (!_isActive)
                return;

            ApplyRainbow();
        }

        private void ApplyRainbow()
        {
            _text.ForceMeshUpdate();
            var textInfo = _text.textInfo;
            if (textInfo.characterCount == 0)
                return;

            float time = Time.time * scrollSpeed;

            for (int i = 0; i < textInfo.characterCount; i++)
            {
                var charInfo = textInfo.characterInfo[i];
                if (!charInfo.isVisible)
                    continue;

                int matIndex = charInfo.materialReferenceIndex;
                int vertIndex = charInfo.vertexIndex;
                var colors = textInfo.meshInfo[matIndex].colors32;

                float hue = (time + i * hueOffsetPerChar) % 1f;
                Color32 c = Color.HSVToRGB(hue, saturation, brightness);

                colors[vertIndex + 0] = c;
                colors[vertIndex + 1] = c;
                colors[vertIndex + 2] = c;
                colors[vertIndex + 3] = c;
            }

            _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }

        private void ResetColor()
        {
            if (_text == null)
                return;

            _text.color = Color.white;
            _text.ForceMeshUpdate();
            _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }
    }
}
