using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 在屏幕内随机位置生成彩色方块，随分数加快生成速度
    /// </summary>
    public class BlockSpawner : MonoBehaviour
    {
        [Header("预制体")]
        [SerializeField] private Block blockPrefab;

        [Header("生成参数")]
        [SerializeField] private float initialSpawnInterval = 1.8f;
        [SerializeField] private float minSpawnInterval = 0.45f;
        [SerializeField] private float intervalReductionPerTier = 0.12f;
        [SerializeField] private int maxBlocksOnScreen = 10;

        [Header("方块尺寸")]
        [SerializeField] private float blockSizeMin = 0.8f;
        [SerializeField] private float blockSizeMax = 1.2f;

        [Header("边距（世界坐标）")]
        [SerializeField] private float marginX = 0.8f;
        [SerializeField] private float marginY = 0.8f;

        private float _spawnInterval;
        private float _timer;
        private bool _isSpawning;
        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
            _spawnInterval = initialSpawnInterval;
        }

        public void StartSpawning()
        {
            _isSpawning = true;
            _timer = 0.5f; // 开局稍快出现第一个方块
        }

        public void StopSpawning()
        {
            _isSpawning = false;
        }

        public void ResetDifficulty()
        {
            _spawnInterval = initialSpawnInterval;
        }

        /// <summary>每 10 分调用一次，加快生成</summary>
        public void IncreaseDifficulty(int score)
        {
            int tier = score / 10;
            _spawnInterval = Mathf.Max(
                minSpawnInterval,
                initialSpawnInterval - tier * intervalReductionPerTier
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

            Vector3 pos = GetRandomSpawnPosition();
            float size = Random.Range(blockSizeMin, blockSizeMax);
            Color color = GameColors.GetRandomColor();

            Block block = Instantiate(blockPrefab, pos, Quaternion.identity, transform);
            block.Initialize(color, size);
        }

        private int CountBlocks()
        {
            return FindObjectsOfType<Block>().Length;
        }

        private Vector3 GetRandomSpawnPosition()
        {
            if (_camera == null)
                _camera = Camera.main;

            float camHeight = _camera.orthographicSize;
            float camWidth = camHeight * _camera.aspect;

            float x = Random.Range(-camWidth + marginX, camWidth - marginX);
            float y = Random.Range(-camHeight + marginY, camHeight - marginY);

            return new Vector3(x, y, 0f);
        }
    }
}
