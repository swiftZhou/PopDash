using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Builds Neon Crystal Canvas UI at runtime.
    /// </summary>
    public static class RuntimeUIBuilder
    {
        public static void Build(UIManager uiManager)
        {
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var safeArea = CreateSafeAreaRoot(canvasGo.transform);

            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            uiManager.gameObject.transform.SetParent(safeArea, false);

            var startPanel = BuildStartPanel(safeArea, out var startBestText, out var startButton);
            var gameplayHud = BuildGameplayHud(safeArea,
                out var scoreText, out var highScoreText, out var comboMultiplierText,
                out var livesDisplay, out var screenFlash,
                out var nextColorText, out var indicator, out var toastText);
            var gameOverPanel = BuildGameOverPanel(safeArea,
                out var finalScoreText, out var beatPercentText, out var newHighScoreText, out var restartButton);

            gameOverPanel.SetActive(false);
            gameplayHud.SetActive(false);

            var soundToggle = BuildSoundToggle(safeArea);

            uiManager.BindReferences(
                startPanel, gameplayHud, gameOverPanel,
                scoreText, highScoreText, comboMultiplierText, livesDisplay, screenFlash,
                nextColorText, indicator, toastText,
                startBestText, startButton,
                finalScoreText, beatPercentText, newHighScoreText, restartButton,
                soundToggle
            );
        }

        private static Transform CreateSafeAreaRoot(Transform canvas)
        {
            var go = new GameObject("SafeArea");
            go.transform.SetParent(canvas, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            go.AddComponent<SafeAreaFitter>();
            return go.transform;
        }

        private static Button BuildSoundToggle(Transform parent)
        {
            var button = NeonCrystalUI.CreateCapsuleButton(parent, "SoundToggleButton", UITexts.SoundOn,
                Vector2.zero, new Vector2(220, 56), anchorTop: true);

            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-16f, -8f);

            return button;
        }

        private static GameObject BuildStartPanel(Transform parent,
            out TextMeshProUGUI bestText, out Button startButton)
        {
            var panel = NeonCrystalUI.CreateGlassPanel(parent, "StartPanel", transparent: true);

            NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "TitleText", UITexts.GameTitle, 88,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 280)),
                88, GameTheme.Primary, titleGlow: true);

            NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "HowToPlayText", UITexts.HowToPlay, 34,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 80)),
                34, GameTheme.MutedText);

            bestText = NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "StartBestText", UITexts.HighScore(0), 40,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -20)),
                40, GameTheme.BodyText);

            startButton = NeonCrystalUI.CreateCapsuleButton(panel.transform, "StartButton", UITexts.TapToStart,
                new Vector2(0, -160), new Vector2(460, 100));

            return panel;
        }

        private static GameObject BuildGameplayHud(Transform parent,
            out TextMeshProUGUI scoreText, out TextMeshProUGUI highScoreText,
            out TextMeshProUGUI comboMultiplierText,
            out LivesDisplayView livesDisplay, out ScreenFlashOverlay screenFlash,
            out TextMeshProUGUI nextColorText, out Image indicator, out TextMeshProUGUI toastText)
        {
            var hud = new GameObject("GameplayHUD");
            hud.transform.SetParent(parent, false);
            var hudRect = hud.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            livesDisplay = BuildLivesDisplay(hud.transform);

            scoreText = NeonCrystalUI.StyleText(
                CreateTextRaw(hud.transform, "ScoreText", UITexts.Score(0), 52,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-20f, -24)),
                52, GameTheme.BodyText, titleGlow: true, glowColor: GameTheme.Primary);
            scoreText.gameObject.AddComponent<UIScalePunch>();

            comboMultiplierText = NeonCrystalUI.StyleText(
                CreateTextRaw(hud.transform, "ComboMultiplierText", "", 44,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(190f, -24)),
                44, GameTheme.ToastGold, titleGlow: true, glowColor: GameTheme.ToastGold);
            comboMultiplierText.gameObject.AddComponent<UIScalePunch>();
            comboMultiplierText.gameObject.SetActive(false);

            highScoreText = NeonCrystalUI.StyleText(
                CreateTextRaw(hud.transform, "HighScoreText", UITexts.HighScore(0), 36,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -88)),
                36, GameTheme.MutedText);

            screenFlash = BuildScreenFlash(hud.transform);

            BuildNextColorHintBox(hud.transform, out nextColorText, out indicator);

            toastText = NeonCrystalUI.StyleText(
                CreateTextRaw(hud.transform, "ToastText", UITexts.SpeedUp, 48,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0)),
                48, GameTheme.ToastGold, titleGlow: true);
            toastText.gameObject.SetActive(false);
            toastText.gameObject.AddComponent<RainbowTextEffect>();

            return hud;
        }

        private static LivesDisplayView BuildLivesDisplay(Transform parent)
        {
            var root = new GameObject("LivesDisplay");
            root.transform.SetParent(parent, false);
            var rootRect = root.AddComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0.5f, 1f);
            rootRect.anchorMax = new Vector2(0.5f, 1f);
            rootRect.pivot = new Vector2(1f, 0.5f);
            rootRect.anchoredPosition = new Vector2(-210f, -24f);
            rootRect.sizeDelta = new Vector2(160, 56);

            var hearts = new TextMeshProUGUI[3];
            for (var i = 0; i < hearts.Length; i++)
            {
                hearts[i] = NeonCrystalUI.StyleText(
                    CreateTextRaw(root.transform, $"LifeHeart{i + 1}", "♥", 44,
                        new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                        new Vector2(18f + i * 46f, 0f)),
                    44, new Color(1f, 0.22f, 0.32f), titleGlow: true,
                    glowColor: new Color(1f, 0.22f, 0.32f));
                var heartRect = hearts[i].GetComponent<RectTransform>();
                heartRect.sizeDelta = new Vector2(44, 56);
                heartRect.pivot = new Vector2(0.5f, 0.5f);
            }

            var view = root.AddComponent<LivesDisplayView>();
            view.Build(hearts);
            return view;
        }

        private static ScreenFlashOverlay BuildScreenFlash(Transform parent)
        {
            var flashGo = new GameObject("DamageFlash");
            flashGo.transform.SetParent(parent, false);
            var rect = flashGo.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = flashGo.AddComponent<Image>();
            image.color = new Color(1f, 0.12f, 0.12f, 0f);
            image.raycastTarget = false;

            var overlay = flashGo.AddComponent<ScreenFlashOverlay>();
            overlay.Configure(image);
            return overlay;
        }

        private static void BuildNextColorHintBox(Transform parent,
            out TextMeshProUGUI nextColorText, out Image indicator)
        {
            var hintBox = new GameObject("NextColorHintBox");
            hintBox.transform.SetParent(parent, false);

            var boxRect = hintBox.AddComponent<RectTransform>();
            boxRect.anchorMin = new Vector2(0.5f, 1f);
            boxRect.anchorMax = new Vector2(0.5f, 1f);
            boxRect.pivot = new Vector2(0.5f, 1f);
            boxRect.anchoredPosition = new Vector2(0, -148);
            boxRect.sizeDelta = new Vector2(520, 150);

            var punch = hintBox.AddComponent<UIScalePunch>();
            punch.Configure(punchScale: 1.1f, duration: 0.14f);

            var labelText = NeonCrystalUI.StyleText(
                CreateTextRaw(hintBox.transform, "NextLabel", UITexts.NextLabel, 22,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -2)),
                22, GameTheme.MutedText);
            labelText.characterSpacing = 8f;

            var glowGo = new GameObject("CrystalGlow");
            glowGo.transform.SetParent(hintBox.transform, false);
            var glow = glowGo.AddComponent<Image>();
            glow.sprite = NeonCrystalSprites.ParticleDot;
            glow.color = new Color(GameColors.Pink.r, GameColors.Pink.g, GameColors.Pink.b, 0.42f);
            glow.raycastTarget = false;
            var glowRect = glowGo.GetComponent<RectTransform>();
            glowRect.anchorMin = new Vector2(0.5f, 1f);
            glowRect.anchorMax = new Vector2(0.5f, 1f);
            glowRect.pivot = new Vector2(0.5f, 0.5f);
            glowRect.anchoredPosition = new Vector2(-78f, -52f);
            glowRect.sizeDelta = new Vector2(96, 96);

            var indicatorGo = new GameObject("NextColorIndicator");
            indicatorGo.transform.SetParent(hintBox.transform, false);
            indicator = indicatorGo.AddComponent<Image>();
            indicator.sprite = GameColors.LoadCrystalSprite(0);
            indicator.color = Color.white;
            indicator.raycastTarget = false;
            var indicatorRect = indicatorGo.GetComponent<RectTransform>();
            indicatorRect.anchorMin = new Vector2(0.5f, 1f);
            indicatorRect.anchorMax = new Vector2(0.5f, 1f);
            indicatorRect.pivot = new Vector2(0.5f, 0.5f);
            indicatorRect.anchoredPosition = new Vector2(-78f, -52f);
            indicatorRect.sizeDelta = new Vector2(64, 64);

            var arrowText = NeonCrystalUI.StyleText(
                CreateTextRaw(hintBox.transform, "DualArrowText", "→", 36,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -52)),
                36, GameTheme.BodyText, titleGlow: true);
            arrowText.gameObject.SetActive(false);

            var secondGlowGo = new GameObject("SecondCrystalGlow");
            secondGlowGo.transform.SetParent(hintBox.transform, false);
            var secondGlow = secondGlowGo.AddComponent<Image>();
            secondGlow.sprite = NeonCrystalSprites.ParticleDot;
            secondGlow.color = new Color(GameColors.Blue.r, GameColors.Blue.g, GameColors.Blue.b, 0.42f);
            secondGlow.raycastTarget = false;
            var secondGlowRect = secondGlowGo.GetComponent<RectTransform>();
            secondGlowRect.anchorMin = new Vector2(0.5f, 1f);
            secondGlowRect.anchorMax = new Vector2(0.5f, 1f);
            secondGlowRect.pivot = new Vector2(0.5f, 0.5f);
            secondGlowRect.anchoredPosition = new Vector2(78f, -52f);
            secondGlowRect.sizeDelta = new Vector2(96, 96);
            secondGlowGo.SetActive(false);

            var secondIndicatorGo = new GameObject("SecondColorIndicator");
            secondIndicatorGo.transform.SetParent(hintBox.transform, false);
            var secondIndicator = secondIndicatorGo.AddComponent<Image>();
            secondIndicator.sprite = GameColors.LoadCrystalSprite(1);
            secondIndicator.color = Color.white;
            secondIndicator.raycastTarget = false;
            var secondIndicatorRect = secondIndicatorGo.GetComponent<RectTransform>();
            secondIndicatorRect.anchorMin = new Vector2(0.5f, 1f);
            secondIndicatorRect.anchorMax = new Vector2(0.5f, 1f);
            secondIndicatorRect.pivot = new Vector2(0.5f, 0.5f);
            secondIndicatorRect.anchoredPosition = new Vector2(78f, -52f);
            secondIndicatorRect.sizeDelta = new Vector2(64, 64);
            secondIndicatorGo.SetActive(false);

            nextColorText = NeonCrystalUI.StyleText(
                CreateTextRaw(hintBox.transform, "NextColorText",
                    UITexts.ColorName(0).ToUpperInvariant(), 40,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -118)),
                40, GameColors.Pink, titleGlow: true, glowColor: GameColors.Pink);
            var nameRect = nextColorText.GetComponent<RectTransform>();
            nameRect.sizeDelta = new Vector2(480, 72);

            var lineGo = new GameObject("AccentLine");
            lineGo.transform.SetParent(hintBox.transform, false);
            var accentLine = lineGo.AddComponent<Image>();
            accentLine.color = GameColors.Pink;
            accentLine.raycastTarget = false;
            var lineRect = lineGo.GetComponent<RectTransform>();
            lineRect.anchorMin = new Vector2(0.5f, 1f);
            lineRect.anchorMax = new Vector2(0.5f, 1f);
            lineRect.pivot = new Vector2(0.5f, 1f);
            lineRect.anchoredPosition = new Vector2(0, -142);
            lineRect.sizeDelta = new Vector2(260, 3);

            var hintView = hintBox.AddComponent<NextColorHintView>();
            hintView.Build(labelText, nextColorText, arrowText, glow, indicator, secondGlow, secondIndicator, accentLine);
        }

        private static GameObject BuildGameOverPanel(Transform parent,
            out TextMeshProUGUI finalScoreText, out TextMeshProUGUI beatPercentText,
            out TextMeshProUGUI newHighScoreText, out Button restartButton)
        {
            var panel = NeonCrystalUI.CreateGlassPanel(parent, "GameOverPanel");
            var overlay = panel.GetComponent<Image>();
            overlay.color = GameTheme.Overlay;

            finalScoreText = NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "FinalScoreText", UITexts.FinalScore(0), 60,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 120)),
                60, GameTheme.BodyText, titleGlow: true);

            beatPercentText = NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "BeatPercentText", UITexts.BeatPercent(0), 42,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40)),
                42, GameTheme.MutedText);

            newHighScoreText = NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "NewHighScoreText", UITexts.NewHighScore, 44,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -30)),
                44, GameTheme.ToastGold, titleGlow: true);

            restartButton = NeonCrystalUI.CreateCapsuleButton(panel.transform, "RestartButton", UITexts.RestartButton,
                new Vector2(0, -140), new Vector2(360, 96));

            return panel;
        }

        private static TextMeshProUGUI CreateTextRaw(Transform parent, string name, string content, int fontSize,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = content;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(900, 120);
            return text;
        }
    }
}
