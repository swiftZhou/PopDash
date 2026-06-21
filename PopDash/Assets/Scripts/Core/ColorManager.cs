using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 管理粉→蓝→黄→绿顺序（按 colorIndex 0–3，与主题皮肤无关）
    /// </summary>
    public class ColorManager : MonoBehaviour
    {
        public static ColorManager Instance { get; private set; }

        private int _currentIndex;
        private int _dualStep;
        private int _dualFirstIndex;
        private int _dualSecondIndex;

        public int CurrentIndex => _currentIndex;
        public bool IsDualModeActive { get; private set; }
        public int DualStep => _dualStep;
        public int DualFirstIndex => _dualFirstIndex;
        public int DualSecondIndex => _dualSecondIndex;

        public int ExpectedColorIndex
        {
            get
            {
                if (IsDualModeActive)
                    return _dualStep == 0 ? _dualFirstIndex : _dualSecondIndex;

                return _currentIndex;
            }
        }

        public Color DualFirstColor => GameColors.GetColor(_dualFirstIndex);
        public Color DualSecondColor => GameColors.GetColor(_dualSecondIndex);

        public Color CurrentExpectedColor => GameColors.GetColor(ExpectedColorIndex);

        public string CurrentColorName => GameColors.EnglishNames[ExpectedColorIndex];

        public event System.Action<Color, string> OnExpectedColorChanged;
        public event System.Action<bool, Color, Color, int> OnDualModeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            GameColors.OnThemeChanged += HandleThemeChanged;
        }

        private void OnDisable()
        {
            GameColors.OnThemeChanged -= HandleThemeChanged;
        }

        public void ResetSequence()
        {
            _currentIndex = 0;
            IsDualModeActive = false;
            _dualStep = 0;
            NotifySingleColorChanged();
        }

        public void EnterDualMode()
        {
            if (IsDualModeActive)
                return;

            _dualFirstIndex = _currentIndex;
            _dualSecondIndex = (_currentIndex + 1) % GameColors.Sequence.Length;
            _dualStep = 0;
            IsDualModeActive = true;
            NotifyDualModeChanged();
        }

        public void ExitDualMode()
        {
            if (!IsDualModeActive)
                return;

            IsDualModeActive = false;
            _dualStep = 0;
            NotifySingleColorChanged();
        }

        /// <summary>点击正确后推进；双色模式下返回是否完成整轮双色</summary>
        public bool AdvanceAfterCorrectClick()
        {
            if (!IsDualModeActive)
            {
                _currentIndex = (_currentIndex + 1) % GameColors.Sequence.Length;
                NotifySingleColorChanged();
                return false;
            }

            if (_dualStep == 0)
            {
                _dualStep = 1;
                NotifyDualModeChanged();
                return false;
            }

            _currentIndex = (_currentIndex + 2) % GameColors.Sequence.Length;
            IsDualModeActive = false;
            _dualStep = 0;
            NotifySingleColorChanged();
            return true;
        }

        public bool IsCorrectColor(int colorIndex)
        {
            return colorIndex == ExpectedColorIndex;
        }

        public bool IsCorrectColor(Color blockColor)
        {
            return IsCorrectColor(GameColors.IndexOf(blockColor));
        }

        /// <summary>兼容旧调用</summary>
        public void AdvanceSequence()
        {
            AdvanceAfterCorrectClick();
        }

        private void HandleThemeChanged()
        {
            if (IsDualModeActive)
                NotifyDualModeChanged();
            else
                NotifySingleColorChanged();
        }

        private void NotifySingleColorChanged()
        {
            OnDualModeChanged?.Invoke(false, default, default, 0);
            OnExpectedColorChanged?.Invoke(CurrentExpectedColor, CurrentColorName);
        }

        private void NotifyDualModeChanged()
        {
            OnDualModeChanged?.Invoke(true, DualFirstColor, DualSecondColor, _dualStep);
            OnExpectedColorChanged?.Invoke(CurrentExpectedColor, CurrentColorName);
        }
    }
}
