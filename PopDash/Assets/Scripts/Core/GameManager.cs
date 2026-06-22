using UnityEngine;

namespace PopDash
{
    public enum GameState
    {
        Ready,
        Playing,
        GameOver
    }

    /// <summary>
    /// 游戏状态、得分、连击倍率、生命值、双色挑战、胜负判定
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public const string HighScoreKey = "PopDash_HighScore";

        public static GameManager Instance { get; private set; }

        [Header("Lives")]
        public int maxLives = 3;

        [Header("Difficulty")]
        [SerializeField] private int scorePerSpeedTier = 10;

        [Header("Combo")]
        [SerializeField] private int comboTier2At = 5;
        [SerializeField] private int comboTier3At = 10;
        [SerializeField] private int comboTier4At = 15;
        [SerializeField] private int maxComboMultiplier = 4;

        [Header("Dual Mode")]
        [SerializeField] private int dualModeScoreInterval = 30;
        [SerializeField] private int dualModeClearBonus = 3;

        [Header("Beat percent range")]
        [SerializeField] private int minBeatPercent = 25;
        [SerializeField] private int maxBeatPercent = 98;

        public GameState State { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int BeatPercent { get; private set; }
        public bool IsNewHighScore { get; private set; }
        public int ComboCount { get; private set; }
        public int ComboMultiplier { get; private set; } = 1;
        public int CurrentLives { get; private set; }
        public bool isRevived;

        public event System.Action<int> OnScoreChanged;
        public event System.Action<int> OnHighScoreChanged;
        public event System.Action<GameState> OnStateChanged;
        public event System.Action<int, int, bool> OnGameOver;
        public event System.Action OnSpeedIncreased;
        public event System.Action OnCycleComplete;
        public event System.Action<int, int> OnComboChanged;
        public event System.Action<int> OnComboTierIncreased;
        public event System.Action<int, int> OnLivesChanged;
        public event System.Action OnLifeLost;
        public event System.Action OnDualModeStarted;
        public event System.Action OnDualModeClear;
        public event System.Action OnPlayerRevived;

        private BlockSpawner _spawner;
        private ColorManager _colorManager;
        private AudioManager _audio;
        private int _nextDualScoreThreshold;
        private int _nextThemeScoreThreshold = 30;

        [Header("Theme")]
        [SerializeField] private int themeSwitchScoreInterval = 30;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        private void Start()
        {
            _spawner = FindObjectOfType<BlockSpawner>();
            _colorManager = ColorManager.Instance;
            _audio = AudioManager.Instance;

            EnsureCameraShake();
            EnterReadyState();
        }

        private void EnsureCameraShake()
        {
            var cam = Camera.main;
            if (cam == null)
                return;

            GameTheme.ApplyCameraBackground(cam);

            if (cam.GetComponent<CameraShake>() == null)
                cam.gameObject.AddComponent<CameraShake>();
        }

        private void EnterReadyState()
        {
            State = GameState.Ready;
            _spawner?.StopSpawning();
            ClearRemainingBlocks();
            OnHighScoreChanged?.Invoke(HighScore);
            OnStateChanged?.Invoke(State);
            _audio?.OnGameStateChanged(State);
        }

        public void StartGame()
        {
            Score = 0;
            BeatPercent = 0;
            IsNewHighScore = false;
            isRevived = false;
            CurrentLives = maxLives;
            ResetCombo();
            _nextDualScoreThreshold = dualModeScoreInterval;
            _nextThemeScoreThreshold = themeSwitchScoreInterval;
            GameColors.SwitchTheme(1);
            State = GameState.Playing;

            _colorManager?.ResetSequence();
            _spawner?.ResetDifficulty();
            _spawner?.StartSpawning();

            OnLivesChanged?.Invoke(CurrentLives, maxLives);
            OnScoreChanged?.Invoke(Score);
            OnStateChanged?.Invoke(State);
            _audio?.OnGameStateChanged(State);
        }

        public void OnBlockClicked(Block block)
        {
            if (State != GameState.Playing || block == null || block.isBomb)
                return;

            if (_colorManager.IsCorrectColor(block.ColorIndex))
                HandleCorrectClick(block);
        }

        public void LoseLife()
        {
            if (State != GameState.Playing)
                return;

            ResetCombo();
            CurrentLives = Mathf.Max(0, CurrentLives - 1);
            OnLivesChanged?.Invoke(CurrentLives, maxLives);
            OnLifeLost?.Invoke();
            _audio?.PlayMissSound();

            if (CurrentLives <= 0)
                EndGame();
        }

        public void LoseAllLives()
        {
            if (State != GameState.Playing)
                return;

            ResetCombo();
            CurrentLives = 0;
            OnLivesChanged?.Invoke(CurrentLives, maxLives);
            OnLifeLost?.Invoke();
            _audio?.PlayWrongSound();
        }

        private void HandleCorrectClick(Block block)
        {
            int previousScore = Score;
            int previousMultiplier = ComboMultiplier;

            ComboCount++;
            ComboMultiplier = CalculateComboMultiplier(ComboCount);
            int points = ComboMultiplier;

            Score += points;
            OnScoreChanged?.Invoke(Score);
            OnComboChanged?.Invoke(ComboCount, ComboMultiplier);

            if (ComboMultiplier > previousMultiplier)
                OnComboTierIncreased?.Invoke(ComboMultiplier);

            _audio?.PlayCorrectSound();
            block.PlayDestroyEffect();

            bool dualCompleted = _colorManager.AdvanceAfterCorrectClick();

            if (dualCompleted)
            {
                Score += dualModeClearBonus;
                OnScoreChanged?.Invoke(Score);
                OnDualModeClear?.Invoke();
                _audio?.PlayCoinSound();
            }

            TrySwitchTheme(previousScore, Score);
            TryStartDualMode(previousScore, Score);

            if (!dualCompleted && _colorManager.CurrentIndex == 0 && !_colorManager.IsDualModeActive)
            {
                OnCycleComplete?.Invoke();
                _audio?.PlayCoinSound();
            }

            if (Score > 0 && Score % scorePerSpeedTier == 0 && Score != previousScore)
            {
                _spawner?.IncreaseDifficulty(Score);
                OnSpeedIncreased?.Invoke();
            }
        }

        private void TrySwitchTheme(int previousScore, int newScore)
        {
            if (previousScore < _nextThemeScoreThreshold && newScore >= _nextThemeScoreThreshold)
            {
                GameColors.SwitchRandomTheme();
                RefreshAllBlockThemes();
                _nextThemeScoreThreshold += themeSwitchScoreInterval;
            }
        }

        private void RefreshAllBlockThemes()
        {
            var blocks = FindObjectsOfType<Block>();
            foreach (var block in blocks)
                block.RefreshThemeSprite();
        }

        private void TryStartDualMode(int previousScore, int newScore)
        {
            if (_colorManager.IsDualModeActive)
                return;

            if (previousScore < _nextDualScoreThreshold && newScore >= _nextDualScoreThreshold)
            {
                _colorManager.EnterDualMode();
                _nextDualScoreThreshold += dualModeScoreInterval;
                OnDualModeStarted?.Invoke();
            }
        }

        private int CalculateComboMultiplier(int comboCount)
        {
            if (comboCount >= comboTier4At)
                return Mathf.Min(maxComboMultiplier, 4);
            if (comboCount >= comboTier3At)
                return 3;
            if (comboCount >= comboTier2At)
                return 2;
            return 1;
        }

        private void ResetCombo()
        {
            ComboCount = 0;
            ComboMultiplier = 1;
            OnComboChanged?.Invoke(ComboCount, ComboMultiplier);
        }

        public void EndGame()
        {
            if (State == GameState.GameOver)
                return;

            State = GameState.GameOver;

            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewHighScore = true;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
                PlayerPrefs.Save();
                OnHighScoreChanged?.Invoke(HighScore);
            }

            BeatPercent = CalculateBeatPercent();

            _spawner?.StopSpawning();
            ClearRemainingBlocks();

            OnStateChanged?.Invoke(State);
            OnGameOver?.Invoke(Score, BeatPercent, IsNewHighScore);
            _audio?.OnGameStateChanged(State);
        }

        public void RestartGame()
        {
            isRevived = false;
            ClearRemainingBlocks();
            StartGame();
        }

        /// <summary>Rewarded ad revive — keeps score/combo, grants one life, resumes play.</summary>
        public void RevivePlayer()
        {
            if (State != GameState.GameOver)
                return;

            isRevived = true;
            CurrentLives = 1;
            State = GameState.Playing;
            Time.timeScale = 1f;

            _spawner?.StartSpawning();

            OnLivesChanged?.Invoke(CurrentLives, maxLives);
            OnStateChanged?.Invoke(State);
            _audio?.OnGameStateChanged(State);
            OnPlayerRevived?.Invoke();
        }

        private void ClearRemainingBlocks()
        {
            var blocks = FindObjectsOfType<Block>();
            foreach (var b in blocks)
                Destroy(b.gameObject);
        }

        private int CalculateBeatPercent()
        {
            float scoreFactor = Mathf.Clamp01(Score / 50f);
            int basePercent = Mathf.RoundToInt(Mathf.Lerp(minBeatPercent, maxBeatPercent, scoreFactor));
            int jitter = Random.Range(-8, 9);
            return Mathf.Clamp(basePercent + jitter, 1, 99);
        }
    }
}
