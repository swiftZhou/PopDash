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
    /// 游戏状态、得分、胜负判定
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("难度")]
        [SerializeField] private int scorePerSpeedTier = 10;

        [Header("击败玩家百分比（随机范围）")]
        [SerializeField] private int minBeatPercent = 25;
        [SerializeField] private int maxBeatPercent = 98;

        public GameState State { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int BeatPercent { get; private set; }

        public event System.Action<int> OnScoreChanged;
        public event System.Action<GameState> OnStateChanged;
        public event System.Action<int, int> OnGameOver; // score, beatPercent

        private BlockSpawner _spawner;
        private ColorManager _colorManager;
        private AudioManager _audio;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            _spawner = FindObjectOfType<BlockSpawner>();
            _colorManager = ColorManager.Instance;
            _audio = AudioManager.Instance;

            // 短暂延迟后自动开始（也可改为点击"开始"按钮触发）
            Invoke(nameof(StartGame), 0.5f);
        }

        public void StartGame()
        {
            Score = 0;
            BeatPercent = 0;
            State = GameState.Playing;

            _colorManager?.ResetSequence();
            _spawner?.ResetDifficulty();
            _spawner?.StartSpawning();

            OnScoreChanged?.Invoke(Score);
            OnStateChanged?.Invoke(State);
        }

        /// <summary>方块被点击时由 Block 调用</summary>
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
            Score++;
            OnScoreChanged?.Invoke(Score);

            _audio?.PlayCorrectSound();
            block.PlayDestroyEffect(); // Block 自行播放消失动画后销毁

            _colorManager.AdvanceSequence();

            if (Score % scorePerSpeedTier == 0)
                _spawner?.IncreaseDifficulty(Score);
        }

        private void HandleWrongClick()
        {
            _audio?.PlayWrongSound();
            EndGame();
        }

        public void EndGame()
        {
            if (State == GameState.GameOver)
                return;

            State = GameState.GameOver;
            BeatPercent = CalculateBeatPercent();

            _spawner?.StopSpawning();
            ClearRemainingBlocks();

            OnStateChanged?.Invoke(State);
            OnGameOver?.Invoke(Score, BeatPercent);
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

        /// <summary>根据得分生成"击败 XX% 玩家"的模拟百分比</summary>
        private int CalculateBeatPercent()
        {
            // 分数越高，百分比倾向越高，再加随机波动
            float scoreFactor = Mathf.Clamp01(Score / 50f);
            int basePercent = Mathf.RoundToInt(Mathf.Lerp(minBeatPercent, maxBeatPercent, scoreFactor));
            int jitter = Random.Range(-8, 9);
            return Mathf.Clamp(basePercent + jitter, 1, 99);
        }
    }
}
