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
    /// 游戏状态、得分、胜负判定、最高分存档
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public const string HighScoreKey = "PopDash_HighScore";

        public static GameManager Instance { get; private set; }

        [Header("Difficulty")]
        [SerializeField] private int scorePerSpeedTier = 10;
        [SerializeField] private int streakForDoubleBonus = 5;

        [Header("Beat percent range")]
        [SerializeField] private int minBeatPercent = 25;
        [SerializeField] private int maxBeatPercent = 98;

        public GameState State { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int BeatPercent { get; private set; }
        public bool IsNewHighScore { get; private set; }

        public event System.Action<int> OnScoreChanged;
        public event System.Action<int> OnHighScoreChanged;
        public event System.Action<GameState> OnStateChanged;
        public event System.Action<int, int, bool> OnGameOver;
        public event System.Action OnSpeedIncreased;
        public event System.Action OnCycleComplete;
        public event System.Action OnDoubleBonus;

        private BlockSpawner _spawner;
        private ColorManager _colorManager;
        private AudioManager _audio;
        private int _consecutiveCorrect;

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
            _consecutiveCorrect = 0;
            State = GameState.Playing;

            _colorManager?.ResetSequence();
            _spawner?.ResetDifficulty();
            _spawner?.StartSpawning();

            OnScoreChanged?.Invoke(Score);
            OnStateChanged?.Invoke(State);
            _audio?.OnGameStateChanged(State);
        }

        public void OnBlockClicked(Block block)
        {
            if (State != GameState.Playing || block == null)
                return;

            if (_colorManager.IsCorrectColor(block.BlockColor))
                HandleCorrectClick(block);
            else
                HandleWrongClick();
        }

        private void HandleCorrectClick(Block block)
        {
            int points = 1;
            if (_consecutiveCorrect >= streakForDoubleBonus)
            {
                points = 2;
                _consecutiveCorrect = 1;
            }
            else
            {
                _consecutiveCorrect++;
            }

            Score += points;
            OnScoreChanged?.Invoke(Score);

            if (points == 2)
                OnDoubleBonus?.Invoke();

            _audio?.PlayCorrectSound();
            block.PlayDestroyEffect();

            _colorManager.AdvanceSequence();

            if (_colorManager.CurrentIndex == 0)
            {
                OnCycleComplete?.Invoke();
                _audio?.PlayCoinSound();
            }

            if (Score % scorePerSpeedTier == 0)
            {
                _spawner?.IncreaseDifficulty(Score);
                OnSpeedIncreased?.Invoke();
            }
        }

        private void HandleWrongClick()
        {
            _consecutiveCorrect = 0;
            _audio?.PlayWrongSound();
            CameraShake.Instance?.Shake();
            EndGame();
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
            ClearRemainingBlocks();
            StartGame();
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
