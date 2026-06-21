using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 游戏四色循环（颜色来自 GameTheme，默认霓虹补色）
    /// 顺序：粉 → 蓝 → 黄 → 绿
    /// </summary>
    public static class GameColors
    {
        public static Color Pink   => GameTheme.ActiveBlockColors[0];
        public static Color Blue   => GameTheme.ActiveBlockColors[1];
        public static Color Yellow => GameTheme.ActiveBlockColors[2];
        public static Color Green  => GameTheme.ActiveBlockColors[3];

        // 兼容旧命名（循环第 1 色 = 粉）
        public static Color Red => Pink;

        public static Color[] Sequence => GameTheme.ActiveBlockColors;

        public static string[] Names => new[] { "粉", "蓝", "黄", "绿" };

        public static string[] HexCodes => GameTheme.ActiveBlockHexCodes;

        public static string[] EnglishNames => new[] { "Pink", "Blue", "Yellow", "Green" };

        public static Color GetRandomColor()
        {
            var colors = Sequence;
            return colors[Random.Range(0, colors.Length)];
        }

        /// <summary>生成方块颜色：偏向当前应点击的颜色，其余为干扰色。</summary>
        public static Color GetWeightedSpawnColor(Color expectedColor, float expectedWeight = 0.55f)
        {
            if (Random.value < expectedWeight)
                return expectedColor;

            var colors = Sequence;
            if (colors.Length <= 1)
                return expectedColor;

            Color pick;
            var attempts = 0;
            do
            {
                pick = colors[Random.Range(0, colors.Length)];
                attempts++;
            } while (ApproximatelyEqual(pick, expectedColor) && attempts < 8);

            return pick;
        }

        public static bool ApproximatelyEqual(Color a, Color b, float threshold = 0.05f)
        {
            return Mathf.Abs(a.r - b.r) < threshold
                && Mathf.Abs(a.g - b.g) < threshold
                && Mathf.Abs(a.b - b.b) < threshold;
        }

        public static int IndexOf(Color color)
        {
            for (int i = 0; i < Sequence.Length; i++)
            {
                if (ApproximatelyEqual(Sequence[i], color))
                    return i;
            }
            return -1;
        }
    }
}
