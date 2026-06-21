using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 游戏四色循环：红 → 蓝 → 黄 → 绿
    /// </summary>
    public static class GameColors
    {
        public static readonly Color Red    = new Color(1f,    0f,    0f,    1f); // #FF0000
        public static readonly Color Blue   = new Color(0f,    0.2f,  1f,    1f); // #0033FF（略调亮，更易辨认）
        public static readonly Color Yellow = new Color(1f,    0.92f, 0f,    1f); // #FFEB00
        public static readonly Color Green  = new Color(0f,    0.85f, 0.2f,  1f); // #00D933

        public static readonly Color[] Sequence =
        {
            Red, Blue, Yellow, Green
        };

        public static readonly string[] Names =
        {
            "红", "蓝", "黄", "绿"
        };

        public static readonly string[] HexCodes =
        {
            "#FF0000", "#0033FF", "#FFEB00", "#00D933"
        };

        public static readonly string[] EnglishNames =
        {
            "Red", "Blue", "Yellow", "Green"
        };

        /// <summary>随机取一种颜色（用于生成方块）</summary>
        public static Color GetRandomColor()
        {
            return Sequence[Random.Range(0, Sequence.Length)];
        }

        /// <summary>判断两个颜色是否相同（忽略 Alpha 微小差异）</summary>
        public static bool ApproximatelyEqual(Color a, Color b, float threshold = 0.05f)
        {
            return Mathf.Abs(a.r - b.r) < threshold
                && Mathf.Abs(a.g - b.g) < threshold
                && Mathf.Abs(a.b - b.b) < threshold;
        }

        /// <summary>在 Sequence 中查找颜色索引，找不到返回 -1</summary>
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
