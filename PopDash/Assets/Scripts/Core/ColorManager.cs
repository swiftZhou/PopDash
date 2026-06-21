using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 管理红→蓝→黄→绿的颜色点击顺序
    /// </summary>
    public class ColorManager : MonoBehaviour
    {
        public static ColorManager Instance { get; private set; }

        private int _currentIndex;

        public int CurrentIndex => _currentIndex;
        public Color CurrentExpectedColor => GameColors.Sequence[_currentIndex];
        public string CurrentColorName => GameColors.Names[_currentIndex];

        public event System.Action<Color, string> OnExpectedColorChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void ResetSequence()
        {
            _currentIndex = 0;
            NotifyColorChanged();
        }

        /// <summary>点击正确后推进到下一个颜色</summary>
        public void AdvanceSequence()
        {
            _currentIndex = (_currentIndex + 1) % GameColors.Sequence.Length;
            NotifyColorChanged();
        }

        /// <summary>判断方块颜色是否为当前应点击的颜色</summary>
        public bool IsCorrectColor(Color blockColor)
        {
            return GameColors.ApproximatelyEqual(blockColor, CurrentExpectedColor);
        }

        private void NotifyColorChanged()
        {
            OnExpectedColorChanged?.Invoke(CurrentExpectedColor, CurrentColorName);
        }
    }
}
