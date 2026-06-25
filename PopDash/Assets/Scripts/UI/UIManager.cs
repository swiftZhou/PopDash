using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Start screen, HUD, lives, game over, combo multiplier, and dual-mode hints
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Auto-create UI")]
        [SerializeField] private bool autoCreateUI = true;

        [Header("Panels")]
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject gameplayHud;
        [SerializeField] private GameObject gameOverPanel;

        [Header("In-game UI")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI highScoreText;
        [SerializeField] private TextMeshProUGUI comboMultiplierText;
        [SerializeField] private LivesDisplayView livesDisplay;
        [SerializeField] private ScreenFlashOverlay screenFlash;
        [SerializeField] private TextMeshProUGUI nextColorText;
        [SerializeField] private Image nextColorIndicator;
        [SerializeField] private TextMeshProUGUI toastText;

        [Header("Start screen")]
        [SerializeField] private TextMeshProUGUI startBestText;
        [SerializeField] private Button startButton;

        [Header("Game over UI")]
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI gameOverBestText;
        [SerializeField] private TextMeshProUGUI beatPercentText;
        [SerializeField] private TextMeshProUGUI newHighScoreText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button soundToggleButton;
        [SerializeField] private Button reviveAdButton;
        [SerializeField] private Button privacyPolicyButton;

        [Header("Settings")]
        [SerializeField] private Button settingsButton;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button settingsRemoveAdsButton;
        [SerializeField] private Button settingsRestoreButton;
        [SerializeField] private Button settingsCloseButton;
        [SerializeField] private TextMeshProUGUI settingsPriceText;
        [SerializeField] private GameObject purchaseLoadingPanel;

        private UIScalePunch _scorePunch;
        private UIScalePunch _comboPunch;
        private UIScalePunch _hintPunch;
        private NextColorHintView _nextHintView;
        private RainbowTextEffect _rainbowText;
        private Coroutine _toastRoutine;

        private void Awake()
        {
            if (!autoCreateUI)
                return;

            if (ShouldRebuildRuntimeUi())
            {
                DestroyExistingRuntimeCanvases();
                RuntimeUIBuilder.Build(this);
            }

            RemoveLegacyGameOverRemoveAdsLink();
        }

        private static bool ShouldRebuildRuntimeUi(UIManager ui)
        {
            if (ui == null || ui.scoreText == null)
                return true;

            if (GameObject.Find("RemoveAdsGameOverButton") != null)
                return true;

            var version = Object.FindObjectOfType<RuntimeUiBuildVersion>();
            return version == null || version.Version < RuntimeUiBuildVersion.Current;
        }

        private bool ShouldRebuildRuntimeUi() => ShouldRebuildRuntimeUi(this);

        private static void DestroyExistingRuntimeCanvases()
        {
            var uiManager = Object.FindObjectOfType<UIManager>();

            var versions = Object.FindObjectsOfType<RuntimeUiBuildVersion>();
            foreach (var marker in versions)
            {
                if (marker == null)
                    continue;

                if (uiManager != null)
                    uiManager.transform.SetParent(null);

                var canvas = marker.GetComponent<Canvas>();
                if (canvas != null)
                    Object.Destroy(canvas.gameObject);
            }

            var legacy = GameObject.Find("RemoveAdsGameOverButton");
            if (legacy == null)
                return;

            var legacyCanvas = legacy.GetComponentInParent<Canvas>();
            if (legacyCanvas == null)
                return;

            if (uiManager != null)
                uiManager.transform.SetParent(null);

            Object.Destroy(legacyCanvas.gameObject);
        }

        private void RemoveLegacyGameOverRemoveAdsLink()
        {
            var legacy = GameObject.Find("RemoveAdsGameOverButton");
            if (legacy != null)
                Destroy(legacy);

            if (gameOverPanel == null)
                return;

            var named = gameOverPanel.transform.Find("RemoveAdsGameOverButton");
            if (named != null)
                Destroy(named.gameObject);

            foreach (var label in gameOverPanel.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (label == null || string.IsNullOrEmpty(label.text))
                    continue;

                if (!label.text.StartsWith("Remove Ads", System.StringComparison.Ordinal))
                    continue;

                var root = label.GetComponent<Button>() != null
                    ? label.gameObject
                    : label.transform.parent != null && label.transform.parent.GetComponent<Button>() != null
                        ? label.transform.parent.gameObject
                        : label.gameObject;

                Destroy(root);
            }
        }

        private void Start()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (newHighScoreText != null)
                newHighScoreText.gameObject.SetActive(false);

            if (toastText != null)
                toastText.gameObject.SetActive(false);

            if (comboMultiplierText != null)
                comboMultiplierText.gameObject.SetActive(false);

            if (startButton != null)
                startButton.onClick.AddListener(OnStartClicked);

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (soundToggleButton != null)
                soundToggleButton.onClick.AddListener(OnSoundToggleClicked);

            if (reviveAdButton != null)
                reviveAdButton.onClick.AddListener(OnReviveAdClicked);

            if (privacyPolicyButton != null)
                privacyPolicyButton.onClick.AddListener(OnPrivacyPolicyClicked);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);

            if (settingsRemoveAdsButton != null)
                settingsRemoveAdsButton.onClick.AddListener(OnSettingsRemoveAdsClicked);

            if (settingsRestoreButton != null)
                settingsRestoreButton.onClick.AddListener(OnRestorePurchasesClicked);

            if (settingsCloseButton != null)
                settingsCloseButton.onClick.AddListener(OnSettingsCloseClicked);

            if (AdManager.Instance != null)
                AdManager.Instance.OnAdsRemoved += RefreshMonetizationButtons;

            if (IAPManager.Instance != null)
            {
                IAPManager.Instance.OnRemoveAdsPurchased += RefreshMonetizationButtons;
                IAPManager.Instance.OnPurchaseFlowStarted += OnPurchaseFlowStarted;
                IAPManager.Instance.OnPurchaseFlowSucceeded += OnPurchaseFlowSucceeded;
                IAPManager.Instance.OnPurchaseFlowFailed += OnPurchaseFlowFailed;
            }

            if (scoreText != null)
                _scorePunch = scoreText.GetComponent<UIScalePunch>();

            if (comboMultiplierText != null)
                _comboPunch = comboMultiplierText.GetComponent<UIScalePunch>();

            if (nextColorIndicator != null)
            {
                var hintRoot = nextColorIndicator.transform.parent;
                _hintPunch = hintRoot?.GetComponent<UIScalePunch>();
                _nextHintView = hintRoot?.GetComponent<NextColorHintView>();
            }

            if (toastText != null)
                _rainbowText = toastText.GetComponent<RainbowTextEffect>();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.OnSoundToggled += UpdateSoundButton;
                UpdateSoundButton(AudioManager.Instance.SoundEnabled);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged += UpdateScore;
                GameManager.Instance.OnHighScoreChanged += UpdateHighScore;
                GameManager.Instance.OnGameOver += ShowGameOver;
                GameManager.Instance.OnStateChanged += OnGameStateChanged;
                GameManager.Instance.OnSpeedIncreased += ShowSpeedUpToast;
                GameManager.Instance.OnCycleComplete += ShowPerfectToast;
                GameManager.Instance.OnComboChanged += UpdateComboDisplay;
                GameManager.Instance.OnComboTierIncreased += ShowComboTierFlash;
                GameManager.Instance.OnLivesChanged += UpdateLivesDisplay;
                GameManager.Instance.OnLifeLost += OnLifeLost;
                GameManager.Instance.OnDualModeClear += ShowDualModeClearToast;
                GameManager.Instance.OnPlayerRevived += OnPlayerRevived;
            }

            if (ColorManager.Instance != null)
            {
                ColorManager.Instance.OnExpectedColorChanged += OnExpectedColorChanged;
                ColorManager.Instance.OnDualModeChanged += OnDualModeChanged;
            }

            GameColors.OnThemeChanged += OnThemeChanged;

            UpdateScore(0);
            UpdateComboDisplay(0, 1);
            UpdateLivesDisplay(
                GameManager.Instance != null ? GameManager.Instance.CurrentLives : 3,
                GameManager.Instance != null ? GameManager.Instance.maxLives : 3);
            UpdateHighScore(GameManager.Instance != null ? GameManager.Instance.HighScore : 0);

            if (GameManager.Instance != null)
                OnGameStateChanged(GameManager.Instance.State);
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused)
                screenFlash?.Clear();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged -= UpdateScore;
                GameManager.Instance.OnHighScoreChanged -= UpdateHighScore;
                GameManager.Instance.OnGameOver -= ShowGameOver;
                GameManager.Instance.OnStateChanged -= OnGameStateChanged;
                GameManager.Instance.OnSpeedIncreased -= ShowSpeedUpToast;
                GameManager.Instance.OnCycleComplete -= ShowPerfectToast;
                GameManager.Instance.OnComboChanged -= UpdateComboDisplay;
                GameManager.Instance.OnComboTierIncreased -= ShowComboTierFlash;
                GameManager.Instance.OnLivesChanged -= UpdateLivesDisplay;
                GameManager.Instance.OnLifeLost -= OnLifeLost;
                GameManager.Instance.OnDualModeClear -= ShowDualModeClearToast;
                GameManager.Instance.OnPlayerRevived -= OnPlayerRevived;
            }

            if (AdManager.Instance != null)
                AdManager.Instance.OnAdsRemoved -= RefreshMonetizationButtons;

            if (IAPManager.Instance != null)
            {
                IAPManager.Instance.OnRemoveAdsPurchased -= RefreshMonetizationButtons;
                IAPManager.Instance.OnPurchaseFlowStarted -= OnPurchaseFlowStarted;
                IAPManager.Instance.OnPurchaseFlowSucceeded -= OnPurchaseFlowSucceeded;
                IAPManager.Instance.OnPurchaseFlowFailed -= OnPurchaseFlowFailed;
            }

            if (AudioManager.Instance != null)
                AudioManager.Instance.OnSoundToggled -= UpdateSoundButton;

            if (ColorManager.Instance != null)
            {
                ColorManager.Instance.OnExpectedColorChanged -= OnExpectedColorChanged;
                ColorManager.Instance.OnDualModeChanged -= OnDualModeChanged;
            }

            GameColors.OnThemeChanged -= OnThemeChanged;
        }

        public void BindReferences(
            GameObject startPanelGo,
            GameObject hud,
            GameObject gameOver,
            TextMeshProUGUI score,
            TextMeshProUGUI highScore,
            TextMeshProUGUI comboMultiplier,
            LivesDisplayView lives,
            ScreenFlashOverlay flash,
            TextMeshProUGUI nextColor,
            Image nextIndicator,
            TextMeshProUGUI toast,
            TextMeshProUGUI startBest,
            Button startBtn,
            TextMeshProUGUI finalScore,
            TextMeshProUGUI beatPercent,
            TextMeshProUGUI newHighScore,
            Button restart,
            TextMeshProUGUI gameOverBest,
            Button soundToggle)
        {
            startPanel = startPanelGo;
            gameplayHud = hud;
            gameOverPanel = gameOver;
            scoreText = score;
            highScoreText = highScore;
            comboMultiplierText = comboMultiplier;
            livesDisplay = lives;
            screenFlash = flash;
            nextColorText = nextColor;
            nextColorIndicator = nextIndicator;
            toastText = toast;
            startBestText = startBest;
            startButton = startBtn;
            finalScoreText = finalScore;
            beatPercentText = beatPercent;
            newHighScoreText = newHighScore;
            restartButton = restart;
            gameOverBestText = gameOverBest;
            soundToggleButton = soundToggle;
        }

        public void BindMonetizationReferences(
            Button reviveAd,
            Button privacyPolicy,
            Button settingsGear,
            GameObject settingsPanelGo,
            Button settingsRemoveAds,
            Button settingsRestore,
            Button settingsClose,
            TextMeshProUGUI settingsPrice,
            GameObject purchaseLoadingPanelGo)
        {
            reviveAdButton = reviveAd;
            privacyPolicyButton = privacyPolicy;
            settingsButton = settingsGear;
            settingsPanel = settingsPanelGo;
            settingsRemoveAdsButton = settingsRemoveAds;
            settingsRestoreButton = settingsRestore;
            settingsCloseButton = settingsClose;
            settingsPriceText = settingsPrice;
            purchaseLoadingPanel = purchaseLoadingPanelGo;

            RefreshMonetizationButtons();
        }

        private void OnGameStateChanged(GameState state)
        {
            if (startPanel != null)
                startPanel.SetActive(state == GameState.Ready);

            if (privacyPolicyButton != null)
                privacyPolicyButton.gameObject.SetActive(state == GameState.Ready);

            if (state == GameState.Playing)
                screenFlash?.Clear();

            if (gameplayHud != null)
                gameplayHud.SetActive(state == GameState.Playing);

            if (gameOverPanel != null && state != GameState.GameOver)
                gameOverPanel.SetActive(false);

            if (livesDisplay != null)
                livesDisplay.gameObject.SetActive(state == GameState.Playing);

            if (settingsPanel != null && state != GameState.Ready)
                settingsPanel.SetActive(false);

            if (state == GameState.Ready)
            {
                UpdateHighScore(GameManager.Instance != null ? GameManager.Instance.HighScore : 0);
                if (settingsPanel != null)
                    settingsPanel.SetActive(false);
            }

            if (state == GameState.Playing && ColorManager.Instance != null)
                RefreshColorHint();
        }

        private void OnExpectedColorChanged(Color color, string _)
        {
            RefreshColorHint();
        }

        private void OnDualModeChanged(bool active, Color first, Color second, int step)
        {
            RefreshColorHint();
        }

        private void OnThemeChanged()
        {
            RefreshColorHint();
        }

        private void OnLifeLost()
        {
            screenFlash?.FlashRed();
            ShowToast(UITexts.MissLife, rainbow: false);
        }

        private void UpdateLivesDisplay(int current, int max)
        {
            livesDisplay?.SetLives(current, max);
        }

        private void RefreshColorHint()
        {
            var colorManager = ColorManager.Instance;
            if (colorManager == null)
                return;

            if (colorManager.IsDualModeActive)
            {
                UpdateDualColorHint(
                    colorManager.DualFirstColor,
                    colorManager.DualSecondColor,
                    colorManager.DualStep,
                    UITexts.ColorName(colorManager.DualFirstIndex),
                    UITexts.ColorName(colorManager.DualSecondIndex));
            }
            else
            {
                UpdateNextColorHint(
                    colorManager.CurrentExpectedColor,
                    UITexts.ColorName(colorManager.ExpectedColorIndex));
            }
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null)
                scoreText.text = UITexts.Score(score);

            if (score > 0 && scoreText != null && scoreText.gameObject.activeInHierarchy)
                _scorePunch?.Punch();

            if (score > 0 && _hintPunch != null && _hintPunch.gameObject.activeInHierarchy)
                _hintPunch.Punch();
        }

        private void UpdateComboDisplay(int comboCount, int multiplier)
        {
            if (comboMultiplierText == null)
                return;

            if (multiplier > 1)
            {
                comboMultiplierText.gameObject.SetActive(true);
                comboMultiplierText.text = UITexts.ComboMultiplier(multiplier);
            }
            else
            {
                comboMultiplierText.gameObject.SetActive(false);
            }
        }

        private void ShowComboTierFlash(int multiplier)
        {
            UpdateComboDisplay(GameManager.Instance != null ? GameManager.Instance.ComboCount : 0, multiplier);
            _comboPunch?.Punch();
        }

        private void UpdateHighScore(int highScore)
        {
            if (highScoreText != null)
                highScoreText.text = UITexts.HighScore(highScore);

            if (startBestText != null)
                startBestText.text = UITexts.HighScoreRich(highScore);
        }

        private void UpdateNextColorHint(Color color, string colorName)
        {
            if (_nextHintView != null)
            {
                _nextHintView.SetSingleTarget(color, colorName);
                return;
            }

            if (nextColorText != null)
            {
                nextColorText.text = colorName.ToUpperInvariant();
                NeonCrystalUI.SetTextGlowColor(nextColorText, color);
            }

            if (nextColorIndicator != null)
            {
                nextColorIndicator.sprite = GameColors.LoadCrystalSprite(GameColors.IndexOf(color));
                nextColorIndicator.color = Color.white;
            }
        }

        private void UpdateDualColorHint(Color first, Color second, int activeStep, string firstName, string secondName)
        {
            if (_nextHintView != null)
            {
                _nextHintView.SetDualTarget(first, second, activeStep, firstName, secondName);
                return;
            }

            if (nextColorText != null)
            {
                nextColorText.text = $"{firstName.ToUpperInvariant()} → {secondName.ToUpperInvariant()}";
                NeonCrystalUI.SetTextGlowColor(nextColorText, activeStep == 0 ? first : second);
            }

            if (nextColorIndicator != null)
            {
                var color = activeStep == 0 ? first : second;
                nextColorIndicator.sprite = GameColors.LoadCrystalSprite(GameColors.IndexOf(color));
                nextColorIndicator.color = Color.white;
            }
        }

        private void ShowGameOver(int score, int beatPercent, bool isNewHighScore)
        {
            if (gameplayHud != null)
                gameplayHud.SetActive(false);

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            screenFlash?.Clear();

            if (finalScoreText != null)
                finalScoreText.text = UITexts.FinalScore(score);

            if (gameOverBestText != null)
            {
                var best = GameManager.Instance != null ? GameManager.Instance.HighScore : score;
                gameOverBestText.text = UITexts.HighScoreRich(best);
            }

            if (beatPercentText != null)
                beatPercentText.text = UITexts.BeatPercent(beatPercent);

            if (newHighScoreText != null)
                newHighScoreText.gameObject.SetActive(isNewHighScore);

            RemoveLegacyGameOverRemoveAdsLink();

            if (settingsPanel != null)
                settingsPanel.SetActive(false);

            if (!MonetizationSettings.HasRemovedAds)
                AdManager.Instance?.LoadInterstitial();

            RefreshMonetizationButtons();
        }

        private void OnPlayerRevived()
        {
            screenFlash?.Clear();

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (gameplayHud != null)
                gameplayHud.SetActive(true);

            if (livesDisplay != null)
                livesDisplay.gameObject.SetActive(true);

            RefreshMonetizationButtons();
        }

        private void RefreshMonetizationButtons()
        {
            bool adsRemoved = MonetizationSettings.HasRemovedAds;
            var game = GameManager.Instance;
            bool canRevive = game != null && !game.isRevived && !adsRemoved;
            bool rewardedReady = AdManager.Instance == null || AdManager.Instance.IsRewardedReady;

            if (reviveAdButton != null)
                reviveAdButton.gameObject.SetActive(canRevive && rewardedReady);

            if (settingsButton != null)
                settingsButton.gameObject.SetActive(!adsRemoved);

            RefreshSettingsPanel();
            RefreshGameOverLayout();
        }

        private void RefreshGameOverLayout()
        {
            bool showRevive = reviveAdButton != null && reviveAdButton.gameObject.activeSelf;
            const float reviveY = -70f;
            const float restartWithReviveY = -195f;
            const float restartSoloY = -90f;

            if (reviveAdButton != null)
            {
                var reviveRect = reviveAdButton.GetComponent<RectTransform>();
                if (reviveRect != null)
                    reviveRect.anchoredPosition = new Vector2(0f, reviveY);
            }

            if (restartButton != null)
            {
                var restartRect = restartButton.GetComponent<RectTransform>();
                if (restartRect != null)
                    restartRect.anchoredPosition = new Vector2(0f, showRevive ? restartWithReviveY : restartSoloY);
            }
        }

        private void RefreshSettingsPanel()
        {
            bool adsRemoved = MonetizationSettings.HasRemovedAds;
            var price = IAPManager.Instance != null
                ? IAPManager.Instance.GetRemoveAdsPriceString()
                : UITexts.RemoveAdsPriceFallback;

            const float btnHeight = 72f;
            const float btnGap = 14f;
            const float primaryWidth = 480f;
            var primarySize = new Vector2(primaryWidth, btnHeight);
            const float purchaseY = -8f;
            const float restoreY = purchaseY - btnHeight * 0.5f - btnGap - btnHeight * 0.5f;
            const float closeY = restoreY - btnHeight * 0.5f - btnGap - btnHeight * 0.5f;

            if (settingsPriceText != null)
            {
                settingsPriceText.text = price;
                settingsPriceText.gameObject.SetActive(!adsRemoved);
            }

            if (settingsRemoveAdsButton != null)
            {
                NeonCrystalUI.ApplySettingsPurchaseButtonVisual(
                    settingsRemoveAdsButton,
                    primarySize,
                    adsRemoved,
                    price,
                    fontSize: 32);

                var purchaseRect = settingsRemoveAdsButton.GetComponent<RectTransform>();
                if (purchaseRect != null)
                    purchaseRect.anchoredPosition = new Vector2(0f, purchaseY);
            }

            if (settingsRestoreButton != null)
                settingsRestoreButton.gameObject.SetActive(!adsRemoved);

            if (settingsCloseButton != null)
            {
                var closeRect = settingsCloseButton.GetComponent<RectTransform>();
                if (closeRect != null)
                    closeRect.anchoredPosition = new Vector2(0f, adsRemoved ? restoreY : closeY);
            }
        }

        private void ShowSpeedUpToast()
        {
            ShowToast(UITexts.SpeedUp, rainbow: false);
        }

        private void ShowPerfectToast()
        {
            ShowToast(UITexts.Perfect, rainbow: true);
        }

        private void ShowDualModeClearToast()
        {
            ShowToast(UITexts.DualModeClear(3), rainbow: true);
        }

        private void ShowToast(string message, bool rainbow)
        {
            if (toastText == null)
                return;

            if (_toastRoutine != null)
                StopCoroutine(_toastRoutine);

            _toastRoutine = StartCoroutine(ToastRoutine(message, rainbow));
        }

        private IEnumerator ToastRoutine(string message, bool rainbow)
        {
            toastText.text = message;
            toastText.gameObject.SetActive(true);
            _rainbowText?.SetEffectActive(rainbow);

            yield return new WaitForSeconds(1.2f);

            _rainbowText?.SetEffectActive(false);
            toastText.gameObject.SetActive(false);
            _toastRoutine = null;
        }

        private void OnStartClicked()
        {
            GameManager.Instance?.StartGame();
        }

        private void OnRestartClicked()
        {
            var game = GameManager.Instance;
            bool showInterstitial = game != null && !game.isRevived && !MonetizationSettings.HasRemovedAds;

            if (showInterstitial && AdManager.Instance != null)
            {
                if (AdManager.Instance.IsInterstitialReady)
                {
                    SetRestartButtonLoading(true);
                    AdManager.Instance.ShowInterstitial(
                        () =>
                        {
                            SetRestartButtonLoading(false);
                            FinishRestart();
                        },
                        () =>
                        {
                            SetRestartButtonLoading(false);
                            FinishRestart();
                        });
                }
                else
                {
                    FinishRestart();
                }

                return;
            }

            FinishRestart();
        }

        private void SetRestartButtonLoading(bool loading)
        {
            if (restartButton == null)
                return;

            restartButton.interactable = !loading;

            var label = restartButton.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = loading ? UITexts.LoadingAd : UITexts.RestartButton;
        }

        private void FinishRestart()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (newHighScoreText != null)
                newHighScoreText.gameObject.SetActive(false);

            GameManager.Instance?.RestartGame();
        }

        private void OnReviveAdClicked()
        {
            if (GameManager.Instance == null || GameManager.Instance.isRevived)
                return;

            if (reviveAdButton != null)
                reviveAdButton.interactable = false;

            screenFlash?.Clear();

            if (AdManager.Instance != null)
                AdManager.Instance.ShowRewardedVideo(null);
            else
                GameManager.Instance.RevivePlayer();
        }

        private void OnSettingsClicked()
        {
            if (settingsPanel == null)
                return;

            settingsPanel.SetActive(true);
            settingsPanel.transform.SetAsLastSibling();
            RefreshSettingsPanel();
        }

        private void OnSettingsCloseClicked()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        }

        private void OnSettingsRemoveAdsClicked()
        {
            if (MonetizationSettings.HasRemovedAds)
                return;

            if (IAPManager.Instance == null)
            {
                ShowToast(UITexts.StoreUnavailable, rainbow: false);
                return;
            }

            if (IAPManager.Instance.IsPurchaseInProgress)
                return;

            IAPManager.Instance.BuyRemoveAds();
        }

        private void OnPurchaseFlowStarted()
        {
            SetPurchaseLoadingVisible(true);
            SetSettingsButtonsInteractable(false);
        }

        private void OnPurchaseFlowSucceeded()
        {
            SetPurchaseLoadingVisible(false);
            SetSettingsButtonsInteractable(true);
            RefreshMonetizationButtons();

            if (settingsPanel != null)
                settingsPanel.SetActive(false);

            ShowToast(UITexts.PurchaseSucceeded, rainbow: false);
        }

        private void OnPurchaseFlowFailed(string message)
        {
            SetPurchaseLoadingVisible(false);
            SetSettingsButtonsInteractable(true);

            if (!string.IsNullOrEmpty(message))
                ShowToast(message, rainbow: false);
        }

        private void SetPurchaseLoadingVisible(bool visible)
        {
            if (purchaseLoadingPanel == null)
                return;

            purchaseLoadingPanel.SetActive(visible);
            if (visible)
                purchaseLoadingPanel.transform.SetAsLastSibling();
        }

        private void SetSettingsButtonsInteractable(bool interactable)
        {
            if (settingsRemoveAdsButton != null)
                settingsRemoveAdsButton.interactable = interactable;

            if (settingsRestoreButton != null)
                settingsRestoreButton.interactable = interactable;

            if (settingsCloseButton != null)
                settingsCloseButton.interactable = interactable;
        }

        private void OnRestorePurchasesClicked()
        {
            IAPManager.Instance?.RestorePurchases();
        }

        private void OnPrivacyPolicyClicked()
        {
            Application.OpenURL(MonetizationSettings.PrivacyPolicyUrl);
        }

        private void OnSoundToggleClicked()
        {
            AudioManager.Instance?.ToggleSound();
        }

        private void UpdateSoundButton(bool enabled)
        {
            if (soundToggleButton == null)
                return;

            var label = soundToggleButton.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = enabled ? UITexts.SoundOn : UITexts.SoundOff;
        }
    }
}
