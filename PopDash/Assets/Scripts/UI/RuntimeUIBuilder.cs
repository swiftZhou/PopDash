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
            canvasGo.AddComponent<RuntimeUiBuildVersion>();

            var safeArea = CreateSafeAreaRoot(canvasGo.transform);

            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            uiManager.gameObject.transform.SetParent(safeArea, false);

            var startPanel = BuildStartPanel(safeArea,
                out var startBestText, out var startButton, out var soundToggle, out var settingsButton,
                out var privacyButton);
            var gameplayHud = BuildGameplayHud(safeArea,
                out var scoreText, out var highScoreText, out var comboMultiplierText,
                out var livesDisplay, out var screenFlash,
                out var nextColorText, out var indicator, out var toastText);
            var gameOverPanel = BuildGameOverPanel(safeArea,
                out var finalScoreText, out var gameOverBestText, out var beatPercentText,
                out var newHighScoreText, out var restartButton, out var reviveAdButton);

            var settingsPanel = BuildSettingsPanel(safeArea,
                out var settingsRemoveAdsButton, out var settingsRestoreButton, out var settingsCloseButton,
                out var settingsPriceText);
            var purchaseLoadingPanel = BuildPurchaseLoadingPanel(safeArea);

            gameOverPanel.SetActive(false);
            gameplayHud.SetActive(false);
            settingsPanel.SetActive(false);
            purchaseLoadingPanel.SetActive(false);

            uiManager.BindReferences(
                startPanel, gameplayHud, gameOverPanel,
                scoreText, highScoreText, comboMultiplierText, livesDisplay, screenFlash,
                nextColorText, indicator, toastText,
                startBestText, startButton,
                finalScoreText, beatPercentText, newHighScoreText, restartButton,
                gameOverBestText,
                soundToggle
            );

            uiManager.BindMonetizationReferences(
                reviveAdButton, privacyButton,
                settingsButton, settingsPanel,
                settingsRemoveAdsButton, settingsRestoreButton, settingsCloseButton,
                settingsPriceText, purchaseLoadingPanel);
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

        private static GameObject BuildStartPanel(Transform parent,
            out TextMeshProUGUI bestText, out Button startButton,
            out Button soundToggle, out Button settingsButton, out Button privacyPolicyButton)
        {
            var panel = NeonCrystalUI.CreateGlassPanel(parent, "StartPanel", transparent: true);

            NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "TitleText", UITexts.GameTitle, 88,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 280)),
                88, GameTheme.TextPrimary, titleGlow: false);
            var titleText = panel.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
            if (titleText != null)
                NeonCrystalUI.ApplyTitleNeonGlow(titleText, GameTheme.NeonPink);

            NeonCrystalUI.StyleMutedMenuText(
                CreateTextRaw(panel.transform, "HowToPlayText", UITexts.HowToPlay, 34,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 80)),
                34, GameTheme.MenuHintText);

            bestText = NeonCrystalUI.StyleBestScoreText(
                CreateTextRaw(panel.transform, "StartBestText", UITexts.HighScoreRich(0), 40,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -20)),
                40);

            const float startCenterY = -160f;
            const float startHeight = 100f;
            const float fullWidth = 460f;
            const float rowGap = 14f;
            var fullSize = new Vector2(fullWidth, startHeight);
            var soundRowY = startCenterY - startHeight * 0.5f - rowGap - startHeight * 0.5f;
            var settingsRowY = soundRowY - startHeight * 0.5f - rowGap - startHeight * 0.5f;

            startButton = NeonCrystalUI.CreateCapsuleButton(panel.transform, "StartButton", UITexts.TapToStart,
                new Vector2(0, startCenterY), fullSize);

            soundToggle = NeonCrystalUI.CreateCapsuleButton(panel.transform, "SoundToggleButton", UITexts.SoundOn,
                new Vector2(0, soundRowY), fullSize);

            settingsButton = NeonCrystalUI.CreateCapsuleButton(panel.transform, "SettingsButton", UITexts.Settings,
                new Vector2(0, settingsRowY), fullSize);

            StyleStartMenuButtonLabel(startButton, 38);
            StyleStartMenuButtonLabel(soundToggle, 38);
            StyleStartMenuButtonLabel(settingsButton, 32);

            privacyPolicyButton = BuildPrivacyPolicyButton(panel.transform);

            return panel;
        }

        private static void StyleStartMenuButtonLabel(Button button, int fontSize)
        {
            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                NeonCrystalUI.StyleText(label, fontSize, GameTheme.TextPrimary, titleGlow: false);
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
            boxRect.sizeDelta = new Vector2(720, 150);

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
            nextColorText.enableWordWrapping = false;
            nextColorText.overflowMode = TextOverflowModes.Overflow;
            var nameRect = nextColorText.GetComponent<RectTransform>();
            nameRect.sizeDelta = new Vector2(700, 72);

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
            out TextMeshProUGUI finalScoreText, out TextMeshProUGUI gameOverBestText,
            out TextMeshProUGUI beatPercentText, out TextMeshProUGUI newHighScoreText,
            out Button restartButton, out Button reviveAdButton)
        {
            const float fullWidth = 480f;
            const float reviveHeight = 100f;
            const float secondaryHeight = 80f;
            var reviveSize = new Vector2(fullWidth, reviveHeight);
            var secondarySize = new Vector2(400f, secondaryHeight);

            var panel = NeonCrystalUI.CreateGlassPanel(parent, "GameOverPanel");
            var overlay = panel.GetComponent<Image>();
            overlay.color = GameTheme.SettingsDimmer;

            finalScoreText = NeonCrystalUI.StyleMutedMenuText(
                CreateTextRaw(panel.transform, "FinalScoreText", UITexts.FinalScore(0), 64,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 200),
                    new Vector2(720f, 90f)),
                64, GameTheme.TextPrimary);

            gameOverBestText = NeonCrystalUI.StyleBestScoreText(
                CreateTextRaw(panel.transform, "GameOverBestText", UITexts.HighScoreRich(0), 44,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 130),
                    new Vector2(720f, 70f)),
                44);

            beatPercentText = NeonCrystalUI.StyleMutedMenuText(
                CreateTextRaw(panel.transform, "BeatPercentText", UITexts.BeatPercent(0), 30,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 75),
                    new Vector2(720f, 60f)),
                30, GameTheme.MenuHintText);

            newHighScoreText = NeonCrystalUI.StyleText(
                CreateTextRaw(panel.transform, "NewHighScoreText", UITexts.NewHighScore, 52,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10),
                    new Vector2(720f, 70f)),
                52, GameTheme.ToastGold, titleGlow: false);
            newHighScoreText.outlineWidth = 0f;

            reviveAdButton = NeonCrystalUI.CreateCapsuleButton(panel.transform, "ReviveAdButton",
                UITexts.WatchAdToRevive,
                new Vector2(0, -70), reviveSize);
            var reviveLabel = reviveAdButton.GetComponentInChildren<TextMeshProUGUI>();
            if (reviveLabel != null)
                NeonCrystalUI.StyleText(reviveLabel, 36, GameTheme.TextPrimary, titleGlow: false);
            reviveAdButton.gameObject.AddComponent<UIBreathScale>();

            restartButton = NeonCrystalUI.CreateGameOverSecondaryButton(panel.transform, "RestartButton",
                UITexts.RestartButton,
                new Vector2(0, -195), secondarySize, fontSize: 32);

            return panel;
        }

        private static GameObject BuildSettingsPanel(Transform parent,
            out Button removeAdsButton, out Button restoreButton, out Button closeButton,
            out TextMeshProUGUI priceText)
        {
            const int modalW = 540;
            const int modalH = 560;
            const float btnHeight = 72f;
            const float btnGap = 14f;
            const float primaryWidth = 480f;
            const float secondaryWidth = 420f;
            var primarySize = new Vector2(primaryWidth, btnHeight);
            var secondarySize = new Vector2(secondaryWidth, btnHeight);

            var panel = NeonCrystalUI.CreateGlassPanel(parent, "SettingsPanel", transparent: true);

            var dimmerGo = new GameObject("SettingsDimmer");
            dimmerGo.transform.SetParent(panel.transform, false);
            StretchToParent(dimmerGo);
            var dimmer = dimmerGo.AddComponent<Image>();
            dimmer.sprite = NeonCrystalSprites.SolidWhite;
            dimmer.type = Image.Type.Simple;
            dimmer.color = GameTheme.SettingsDimmer;
            dimmer.raycastTarget = true;

            var boxGo = new GameObject("SettingsBox");
            boxGo.transform.SetParent(panel.transform, false);
            var boxRect = boxGo.AddComponent<RectTransform>();
            boxRect.anchorMin = new Vector2(0.5f, 0.5f);
            boxRect.anchorMax = new Vector2(0.5f, 0.5f);
            boxRect.pivot = new Vector2(0.5f, 0.5f);
            boxRect.anchoredPosition = Vector2.zero;
            boxRect.sizeDelta = new Vector2(modalW, modalH);

            var backingGo = new GameObject("Backing");
            backingGo.transform.SetParent(boxGo.transform, false);
            StretchToParent(backingGo);
            var boxBacking = backingGo.AddComponent<Image>();
            boxBacking.sprite = NeonCrystalSprites.SolidWhite;
            boxBacking.type = Image.Type.Simple;
            boxBacking.color = GameTheme.ModalPanelFill;
            boxBacking.raycastTarget = false;

            NeonCrystalUI.ApplyModalPanel(boxGo, modalW, modalH, alpha: 1f);

            NeonCrystalUI.StyleText(
                CreateTextRaw(boxGo.transform, "SettingsTitle", UITexts.SettingsTitle, 48,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 220)),
                48, GameTheme.SettingsTitleText, titleGlow: true, glowColor: GameTheme.SettingsTitleText);
            var titleTmp = boxGo.transform.Find("SettingsTitle")?.GetComponent<TextMeshProUGUI>();
            if (titleTmp != null)
                titleTmp.outlineWidth = 0f;

            NeonCrystalUI.StyleSettingsBodyText(
                CreateTextRaw(boxGo.transform, "SettingsSubtitle", UITexts.RemoveAdsSubtitle, 26,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 150),
                    new Vector2(480f, 100f)),
                26);

            priceText = NeonCrystalUI.StyleSettingsPriceText(
                CreateTextRaw(boxGo.transform, "SettingsPriceText", UITexts.RemoveAdsPriceFallback, 56,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 72),
                    new Vector2(480f, 80f)),
                56);

            var purchaseY = -8f;
            var restoreY = purchaseY - btnHeight * 0.5f - btnGap - btnHeight * 0.5f;
            var closeY = restoreY - btnHeight * 0.5f - btnGap - btnHeight * 0.5f;

            removeAdsButton = NeonCrystalUI.CreateCapsuleButton(boxGo.transform, "SettingsRemoveAdsButton",
                UITexts.RemoveAds,
                new Vector2(0, purchaseY), primarySize);

            var removeAdsLabel = removeAdsButton.GetComponentInChildren<TextMeshProUGUI>();
            if (removeAdsLabel != null)
                NeonCrystalUI.StyleText(removeAdsLabel, 32, GameTheme.TextPrimary, titleGlow: false);

            restoreButton = NeonCrystalUI.CreateDimActionButton(boxGo.transform, "SettingsRestoreButton",
                UITexts.RestorePurchases,
                new Vector2(0, restoreY), secondarySize, fontSize: 28);

            closeButton = NeonCrystalUI.CreateDimActionButton(boxGo.transform, "SettingsCloseButton",
                UITexts.Close,
                new Vector2(0, closeY), secondarySize, fontSize: 28);

            panel.SetActive(false);
            return panel;
        }

        private static GameObject BuildPurchaseLoadingPanel(Transform parent)
        {
            var panel = new GameObject("PurchaseLoadingPanel");
            panel.transform.SetParent(parent, false);
            StretchToParent(panel);

            var dimmer = panel.AddComponent<Image>();
            dimmer.sprite = NeonCrystalSprites.SolidWhite;
            dimmer.type = Image.Type.Simple;
            dimmer.color = GameTheme.SettingsDimmer;
            dimmer.raycastTarget = true;

            var boxGo = new GameObject("LoadingBox");
            boxGo.transform.SetParent(panel.transform, false);
            var boxRect = boxGo.AddComponent<RectTransform>();
            boxRect.anchorMin = new Vector2(0.5f, 0.5f);
            boxRect.anchorMax = new Vector2(0.5f, 0.5f);
            boxRect.pivot = new Vector2(0.5f, 0.5f);
            boxRect.anchoredPosition = Vector2.zero;
            boxRect.sizeDelta = new Vector2(520f, 220f);

            var backing = boxGo.AddComponent<Image>();
            backing.sprite = NeonCrystalSprites.SolidWhite;
            backing.type = Image.Type.Simple;
            backing.color = new Color(0.145f, 0.145f, 0.196f, 0.98f);
            backing.raycastTarget = true;

            NeonCrystalUI.StyleText(
                CreateTextRaw(boxGo.transform, "PurchaseLoadingText", UITexts.ProcessingPurchase, 36,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                    new Vector2(460f, 120f)),
                36, GameTheme.TextPrimary, titleGlow: false);

            return panel;
        }

        private static void StretchToParent(GameObject go)
        {
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Button BuildPrivacyPolicyButton(Transform parent)
        {
            var go = new GameObject("PrivacyPolicyButton");
            go.transform.SetParent(parent, false);

            var button = go.AddComponent<Button>();
            var text = go.AddComponent<TextMeshProUGUI>();
            NeonCrystalUI.StyleText(text, 22, GameTheme.PrivacyPolicyText, titleGlow: false);
            text.outlineWidth = 0f;
            text.text = UITexts.PrivacyPolicy;
            text.raycastTarget = true;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 24f);
            rect.sizeDelta = new Vector2(320f, 48f);

            button.targetGraphic = text;
            return button;
        }

        private static TextMeshProUGUI CreateTextRaw(Transform parent, string name, string content, int fontSize,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2? sizeDelta = null)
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
            rect.sizeDelta = sizeDelta ?? new Vector2(900, 120);
            return text;
        }
    }
}
