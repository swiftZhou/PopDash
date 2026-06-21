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
        [SerializeField] private TextMeshProUGUI beatPercentText;
        [SerializeField] private TextMeshProUGUI newHighScoreText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button soundToggleButton;

        private UIScalePunch _scorePunch;
        private UIScalePunch _comboPunch;
        private UIScalePunch _hintPunch;
        private NextColorHintView _nextHintView;
        private RainbowTextEffect _rainbowText;
        private Coroutine _toastRoutine;

        private void Awake()
        {
            if (autoCreateUI && scoreText == null)
                RuntimeUIBuilder.Build(this);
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
            soundToggleButton = soundToggle;
        }

        private void OnGameStateChanged(GameState state)
        {
            if (startPanel != null)
                startPanel.SetActive(state == GameState.Ready);

            if (gameplayHud != null)
                gameplayHud.SetActive(state == GameState.Playing || state == GameState.GameOver);

            if (gameOverPanel != null && state != GameState.GameOver)
                gameOverPanel.SetActive(false);

            if (livesDisplay != null)
                livesDisplay.gameObject.SetActive(state == GameState.Playing);

            if (state == GameState.Ready)
                UpdateHighScore(GameManager.Instance != null ? GameManager.Instance.HighScore : 0);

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
                startBestText.text = UITexts.HighScore(highScore);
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
            if (livesDisplay != null)
                livesDisplay.gameObject.SetActive(false);

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            if (finalScoreText != null)
                finalScoreText.text = UITexts.FinalScore(score);

            if (beatPercentText != null)
                beatPercentText.text = UITexts.BeatPercent(beatPercent);

            if (newHighScoreText != null)
                newHighScoreText.gameObject.SetActive(isNewHighScore);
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
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (newHighScoreText != null)
                newHighScoreText.gameObject.SetActive(false);

            GameManager.Instance?.RestartGame();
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
