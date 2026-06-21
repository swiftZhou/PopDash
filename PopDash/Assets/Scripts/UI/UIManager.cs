using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// 分数、下一颜色提示、游戏结束面板
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("游戏中 UI")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI nextColorText;
        [SerializeField] private Image nextColorIndicator;

        [Header("游戏结束 UI")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI beatPercentText;
        [SerializeField] private Button restartButton;

        private void Start()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged += UpdateScore;
                GameManager.Instance.OnGameOver += ShowGameOver;
            }

            if (ColorManager.Instance != null)
                ColorManager.Instance.OnExpectedColorChanged += UpdateNextColorHint;

            UpdateScore(0);
            if (ColorManager.Instance != null)
                UpdateNextColorHint(ColorManager.Instance.CurrentExpectedColor, ColorManager.Instance.CurrentColorName);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged -= UpdateScore;
                GameManager.Instance.OnGameOver -= ShowGameOver;
            }

            if (ColorManager.Instance != null)
                ColorManager.Instance.OnExpectedColorChanged -= UpdateNextColorHint;
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null)
                scoreText.text = $"得分: {score}";
        }

        private void UpdateNextColorHint(Color color, string colorName)
        {
            if (nextColorText != null)
                nextColorText.text = $"下一个: {colorName}";

            if (nextColorIndicator != null)
                nextColorIndicator.color = color;
        }

        private void ShowGameOver(int score, int beatPercent)
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            if (finalScoreText != null)
                finalScoreText.text = $"最终得分: {score}";

            if (beatPercentText != null)
                beatPercentText.text = $"你击败了 {beatPercent}% 的玩家";
        }

        private void OnRestartClicked()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            GameManager.Instance?.RestartGame();
        }
    }
}
