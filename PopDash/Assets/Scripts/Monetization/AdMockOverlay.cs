using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Visible fullscreen mock ad for Editor / builds without AdMob SDK.
    /// Real device builds with GOOGLE_MOBILE_ADS use AdMob instead.
    /// </summary>
    public class AdMockOverlay : MonoBehaviour
    {
        public static AdMockOverlay Instance { get; private set; }

        private GameObject _root;
        private TextMeshProUGUI _titleText;
        private TextMeshProUGUI _bodyText;
        private Button _closeButton;
        private Action _onClosed;

        public static bool IsStubMode
        {
            get
            {
#if GOOGLE_MOBILE_ADS && UNITY_IOS
                return false;
#else
                return true;
#endif
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoCreate()
        {
            if (!IsStubMode || Instance != null)
                return;

            var go = new GameObject("AdMockOverlay");
            go.AddComponent<AdMockOverlay>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildUi();
            _root.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void ShowInterstitial(Action onClosed)
        {
            Show(
                "Test Interstitial Ad",
                "This mock ad appears in Editor when AdMob SDK is not installed.\nOn device, a real full-screen ad shows here.",
                "Close Ad",
                onClosed,
                grantReward: false);
        }

        public void ShowRewarded(Action onClosed)
        {
            Show(
                "Test Rewarded Ad",
                "Watch this mock ad to revive.\nOn device, a real rewarded video plays here.",
                "Grant Reward",
                onClosed,
                grantReward: true);
        }

        private void Show(string title, string body, string buttonLabel, Action onClosed, bool grantReward)
        {
            if (_root == null)
                BuildUi();

            _onClosed = onClosed;
            _titleText.text = title;
            _bodyText.text = body;
            _closeButton.GetComponentInChildren<TextMeshProUGUI>().text = buttonLabel;
            _root.SetActive(true);
        }

        private void Dismiss()
        {
            _root.SetActive(false);
            var callback = _onClosed;
            _onClosed = null;
            callback?.Invoke();
        }

        private void BuildUi()
        {
            _root = new GameObject("MockAdCanvas");
            _root.transform.SetParent(transform, false);

            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            var scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            _root.AddComponent<GraphicRaycaster>();

            var dimmer = CreateRect("Dimmer", _root.transform);
            Stretch(dimmer);
            var dimmerImage = dimmer.gameObject.AddComponent<Image>();
            dimmerImage.color = new Color(0f, 0f, 0f, 0.92f);
            dimmerImage.raycastTarget = true;

            var card = CreateRect("Card", _root.transform);
            var cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.pivot = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(860f, 980f);
            cardRect.anchoredPosition = Vector2.zero;

            var cardImage = card.gameObject.AddComponent<Image>();
            cardImage.color = new Color(0.12f, 0.12f, 0.16f, 1f);

            _titleText = CreateLabel("Title", card, 52, new Vector2(0, 300), GameTheme.Primary);
            _titleText.text = "Test Ad";

            _bodyText = CreateLabel("Body", card, 34, new Vector2(0, 80), GameTheme.TextPrimary);
            _bodyText.fontStyle = FontStyles.Normal;
            _bodyText.text = "Mock ad placeholder";

            var badge = CreateLabel("Badge", card, 24, new Vector2(0, -120), GameTheme.MenuHintText);
            badge.text = "EDITOR / STUB MODE — Install AdMob for real ads on iPhone";

            var buttonGo = new GameObject("CloseButton");
            buttonGo.transform.SetParent(card, false);
            var buttonRect = buttonGo.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0f);
            buttonRect.anchorMax = new Vector2(0.5f, 0f);
            buttonRect.pivot = new Vector2(0.5f, 0f);
            buttonRect.anchoredPosition = new Vector2(0f, 48f);
            buttonRect.sizeDelta = new Vector2(420f, 88f);

            var buttonImage = buttonGo.AddComponent<Image>();
            buttonImage.sprite = NeonCrystalSprites.GetCapsuleButton(420, 88);
            buttonImage.type = Image.Type.Simple;
            _closeButton = buttonGo.AddComponent<Button>();
            _closeButton.targetGraphic = buttonImage;
            _closeButton.onClick.AddListener(Dismiss);

            var buttonLabel = CreateLabel("Label", buttonGo.transform, 32, Vector2.zero, GameTheme.TextPrimary);
            Stretch(buttonLabel.rectTransform);
            buttonLabel.text = "Close Ad";
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.AddComponent<RectTransform>();
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static TextMeshProUGUI CreateLabel(string name, Transform parent, int size, Vector2 pos, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(760f, 260f);

            var text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.enableWordWrapping = true;

            var font = NeonCrystalUI.Font;
            if (font != null)
                text.font = font;

            return text;
        }
    }
}
