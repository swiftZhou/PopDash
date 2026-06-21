using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Builds Canvas UI at runtime: start screen, HUD, game over
    /// </summary>
    public static class RuntimeUIBuilder
    {
        public static void Build(UIManager uiManager)
        {
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            uiManager.gameObject.transform.SetParent(canvasGo.transform, false);

            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            var startPanel = BuildStartPanel(canvasGo.transform, out var startBestText, out var startButton);
            var gameplayHud = BuildGameplayHud(canvasGo.transform,
                out var scoreText, out var highScoreText, out var nextColorText,
                out var indicator, out var toastText);
            var gameOverPanel = BuildGameOverPanel(canvasGo.transform,
                out var finalScoreText, out var beatPercentText, out var newHighScoreText, out var restartButton);

            gameOverPanel.SetActive(false);
            gameplayHud.SetActive(false);

            var soundToggle = BuildSoundToggle(canvasGo.transform);

            uiManager.BindReferences(
                startPanel, gameplayHud, gameOverPanel,
                scoreText, highScoreText, nextColorText, indicator, toastText,
                startBestText, startButton,
                finalScoreText, beatPercentText, newHighScoreText, restartButton,
                soundToggle
            );
        }

        private static Button BuildSoundToggle(Transform parent)
        {
            return CreateButton(parent, "SoundToggleButton", UITexts.SoundOn,
                new Vector2(380, -60), new Vector2(260, 64), new Color(0.18f, 0.22f, 0.32f, 0.9f),
                anchorTop: true);
        }

        private static GameObject BuildStartPanel(Transform parent,
            out TextMeshProUGUI bestText, out Button startButton)
        {
            var panel = CreatePanel(parent, "StartPanel", new Color(0.06f, 0.07f, 0.14f, 0.95f));

            CreateText(panel.transform, "TitleText", UITexts.GameTitle, 88,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 280),
                new Color(1f, 0.45f, 0.35f));

            CreateText(panel.transform, "HowToPlayText", UITexts.HowToPlay, 34,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 80),
                new Color(0.85f, 0.88f, 0.95f));

            bestText = CreateText(panel.transform, "StartBestText", UITexts.HighScore(0), 40,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -20),
                Color.white);

            startButton = CreateButton(panel.transform, "StartButton", UITexts.TapToStart,
                new Vector2(0, -160), new Vector2(420, 100), new Color(0.25f, 0.75f, 0.45f));

            return panel;
        }

        private static GameObject BuildGameplayHud(Transform parent,
            out TextMeshProUGUI scoreText, out TextMeshProUGUI highScoreText,
            out TextMeshProUGUI nextColorText, out Image indicator, out TextMeshProUGUI toastText)
        {
            var hud = new GameObject("GameplayHUD");
            hud.transform.SetParent(parent, false);
            var hudRect = hud.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            scoreText = CreateText(hud.transform, "ScoreText", UITexts.Score(0), 52,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -100), Color.white);
            scoreText.gameObject.AddComponent<UIScalePunch>();
            highScoreText = CreateText(hud.transform, "HighScoreText", UITexts.HighScore(0), 36,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -170), Color.white);
            nextColorText = CreateText(hud.transform, "NextColorText", UITexts.NextColor(UITexts.ColorName(0)), 40,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -250), Color.white);

            var indicatorGo = new GameObject("NextColorIndicator");
            indicatorGo.transform.SetParent(hud.transform, false);
            indicator = indicatorGo.AddComponent<Image>();
            indicator.color = GameColors.Red;
            var indicatorRect = indicatorGo.GetComponent<RectTransform>();
            indicatorRect.anchorMin = new Vector2(0.5f, 1f);
            indicatorRect.anchorMax = new Vector2(0.5f, 1f);
            indicatorRect.pivot = new Vector2(0.5f, 1f);
            indicatorRect.anchoredPosition = new Vector2(0, -320);
            indicatorRect.sizeDelta = new Vector2(72, 72);

            toastText = CreateText(hud.transform, "ToastText", UITexts.SpeedUp, 48,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0),
                new Color(1f, 0.9f, 0.3f));
            toastText.gameObject.SetActive(false);

            return hud;
        }

        private static GameObject BuildGameOverPanel(Transform parent,
            out TextMeshProUGUI finalScoreText, out TextMeshProUGUI beatPercentText,
            out TextMeshProUGUI newHighScoreText, out Button restartButton)
        {
            var panel = CreatePanel(parent, "GameOverPanel", new Color(0f, 0f, 0f, 0.78f));

            finalScoreText = CreateText(panel.transform, "FinalScoreText", UITexts.FinalScore(0), 60,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 120), Color.white);
            beatPercentText = CreateText(panel.transform, "BeatPercentText", UITexts.BeatPercent(0), 42,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), Color.white);
            newHighScoreText = CreateText(panel.transform, "NewHighScoreText", UITexts.NewHighScore, 44,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -30),
                new Color(1f, 0.85f, 0.2f));

            restartButton = CreateButton(panel.transform, "RestartButton", UITexts.RestartButton,
                new Vector2(0, -140), new Vector2(320, 90), new Color(0.2f, 0.55f, 1f));

            return panel;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string content, int fontSize,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(900, 120);
            return text;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return go;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos,
            Vector2 size, Color bgColor, bool anchorTop = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<Image>();
            image.color = bgColor;

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = bgColor * 1.15f;
            colors.pressedColor = bgColor * 0.85f;
            button.colors = colors;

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

            var text = CreateText(go.transform, "Text", label, anchorTop ? 28 : 40,
                Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return button;
        }
    }
}
