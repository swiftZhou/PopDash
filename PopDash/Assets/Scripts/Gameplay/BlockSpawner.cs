using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 从屏幕顶端生成方块并下落，随分数加快生成与下落速度
    /// </summary>
    public class BlockSpawner : MonoBehaviour
    {
        [Header("预制体")]
        [SerializeField] private Block blockPrefab;

        public void SetBlockPrefab(Block prefab)
        {
            blockPrefab = prefab;
        }

        [Header("生成参数")]
        [SerializeField] private float initialSpawnInterval = 1.2f;
        [SerializeField] private float minSpawnInterval = 0.4f;
        [SerializeField] private float intervalReductionPerTier = 0.12f;
        [SerializeField] private int maxBlocksOnScreen = 8;

        [Header("下落速度")]
        [SerializeField] private float initialFallSpeed = 2.8f;
        [SerializeField] private float maxFallSpeed = 7f;
        [SerializeField] private float fallSpeedIncreasePerTier = 0.4f;

        [Header("方块尺寸")]
        [SerializeField] private float blockSizeMin = 0.8f;
        [SerializeField] private float blockSizeMax = 1.2f;

        [Header("边距（世界坐标）")]
        [SerializeField] private float marginX = 0.8f;
        [SerializeField] private float spawnYOffset = 0.5f;

        [Header("颜色生成（目标色更容易出现，但不保证每次）")]
        [SerializeField] [Range(0.25f, 0.6f)] private float expectedColorWeight = 0.45f;
        [SerializeField] [Range(0.45f, 0.8f)] private float missingExpectedWeight = 0.70f;
        [SerializeField] private int forceExpectedAfterMisses = 4;

        [Header("炸弹")]
        [SerializeField] private int bombMinScore = 10;
        [SerializeField] [Range(0f, 0.5f)] private float bombSpawnChance = 0.12f;

        private float _spawnInterval;
        private float _fallSpeed;
        private float _timer;
        private int _spawnsWithoutExpected;
        private bool _isSpawning;
        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
            ResetDifficulty();
        }

        public void StartSpawning()
        {
            _isSpawning = true;
            _spawnsWithoutExpected = 0;
            _timer = _spawnInterval * 0.5f;
        }

        public void StopSpawning()
        {
            _isSpawning = false;
        }

        public void ResetDifficulty()
        {
            _spawnInterval = initialSpawnInterval;
            _fallSpeed = initialFallSpeed;
        }

        /// <summary>每 10 分调用一次，加快生成与下落</summary>
        public void IncreaseDifficulty(int score)
        {
            int tier = score / 10;
            _spawnInterval = Mathf.Max(
                minSpawnInterval,
                initialSpawnInterval - tier * intervalReductionPerTier
            );
            _fallSpeed = Mathf.Min(
                maxFallSpeed,
                initialFallSpeed + tier * fallSpeedIncreasePerTier
            );
        }

        private void Update()
        {
            if (!_isSpawning || blockPrefab == null)
                return;

            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
                return;

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                TrySpawn();
                _timer = _spawnInterval;
            }
        }

        private void TrySpawn()
        {
            if (CountBlocks() >= maxBlocksOnScreen)
                return;

            Vector3 pos = GetSpawnPosition();
            float size = Random.Range(blockSizeMin, blockSizeMax);

            Block block = Instantiate(blockPrefab, pos, Quaternion.identity, transform);

            if (ShouldSpawnBomb())
                block.InitializeAsBomb(size, _fallSpeed);
            else
                block.Initialize(PickSpawnColor(), size, _fallSpeed);
        }

        private bool ShouldSpawnBomb()
        {
            if (bombSpawnChance <= 0f)
                return false;

            var game = GameManager.Instance;
            if (game == null || game.Score < bombMinScore)
                return false;

            return Random.value < bombSpawnChance;
        }

        private Color PickSpawnColor()
        {
            var colorManager = ColorManager.Instance;
            if (colorManager == null)
                return GameColors.GetRandomColor();

            var expected = colorManager.CurrentExpectedColor;
            var hasExpected = HasExpectedColorOnScreen();

            if (hasExpected)
            {
                _spawnsWithoutExpected = 0;
                return GameColors.GetWeightedSpawnColor(expected, expectedColorWeight);
            }

            _spawnsWithoutExpected++;
            if (_spawnsWithoutExpected >= forceExpectedAfterMisses)
            {
                _spawnsWithoutExpected = 0;
                return expected;
            }

            return GameColors.GetWeightedSpawnColor(expected, missingExpectedWeight);
        }

        private bool HasExpectedColorOnScreen()
        {
            var colorManager = ColorManager.Instance;
            if (colorManager == null)
                return false;

            var expectedIndex = colorManager.ExpectedColorIndex;
            var blocks = FindObjectsOfType<Block>();
            for (var i = 0; i < blocks.Length; i++)
            {
                if (blocks[i].isBomb)
                    continue;

                if (blocks[i].ColorIndex == expectedIndex)
                    return true;
            }

            return false;
        }

        private int CountBlocks()
        {
            return FindObjectsOfType<Block>().Length;
        }

        private Vector3 GetSpawnPosition()
        {
            if (_camera == null)
                _camera = Camera.main;

            float camHeight = _camera.orthographicSize;
            float camWidth = camHeight * _camera.aspect;

            float x = Random.Range(-camWidth + marginX, camWidth - marginX);
            float y = camHeight - spawnYOffset;

            return new Vector3(x, y, 0f);
        }
    }
}
