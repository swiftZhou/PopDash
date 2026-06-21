using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 四色循环：Theme1/2/3 各 4 张 AI 成品水晶图（Resources 路径，无 .png 后缀）
    /// </summary>
    public static class GameColors
    {
        public const float ThemeTransitionDuration = 0.5f;

        public static readonly string[] Theme1Paths =
        {
            "Crystals/Theme1/pink_crystal",
            "Crystals/Theme1/blue_crystal",
            "Crystals/Theme1/yellow_crystal",
            "Crystals/Theme1/green_crystal"
        };

        public static readonly string[] Theme2Paths =
        {
            "Crystals/Theme2/red_crystal",
            "Crystals/Theme2/purple_crystal",
            "Crystals/Theme2/orange_crystal",
            "Crystals/Theme2/cyan_crystal"
        };

        public static readonly string[] Theme3Paths =
        {
            "Crystals/Theme3/violet_crystal",
            "Crystals/Theme3/deep_blue_crystal",
            "Crystals/Theme3/amber_crystal",
            "Crystals/Theme3/emerald_crystal"
        };

        public static readonly Color[] Theme1Colors =
        {
            new Color(1f, 0.18f, 0.58f),
            new Color(0f, 0.76f, 1f),
            new Color(1f, 0.88f, 0.21f),
            new Color(0f, 0.96f, 0.63f)
        };

        public static readonly Color[] Theme2Colors =
        {
            new Color(1f, 0.3f, 0.3f),
            new Color(0.6f, 0.35f, 0.71f),
            new Color(1f, 0.62f, 0.26f),
            new Color(0f, 0.8f, 0.8f)
        };

        public static readonly Color[] Theme3Colors =
        {
            new Color(0.58f, 0.35f, 0.92f),
            new Color(0.12f, 0.38f, 0.82f),
            new Color(1f, 0.72f, 0.18f),
            new Color(0.15f, 0.82f, 0.48f)
        };

        public static string[] CurrentTheme = Theme1Paths;
        public static int ActiveThemeIndex { get; private set; } = 1;

        public static event System.Action OnThemeChanged;

        public static Color[] Sequence => GetColorsForTheme(ActiveThemeIndex);

        public static Color Pink   => Sequence[0];
        public static Color Blue   => Sequence[1];
        public static Color Yellow => Sequence[2];
        public static Color Green  => Sequence[3];
        public static Color Red    => Pink;

        public static string[] Names => ActiveThemeIndex switch
        {
            2 => new[] { "红", "紫", "橙", "青" },
            3 => new[] { "紫", "深蓝", "琥珀", "翡翠" },
            _ => new[] { "粉", "蓝", "黄", "绿" }
        };

        public static string[] EnglishNames => ActiveThemeIndex switch
        {
            2 => new[] { "Red", "Purple", "Orange", "Cyan" },
            3 => new[] { "Violet", "Deep Blue", "Amber", "Emerald" },
            _ => new[] { "Pink", "Blue", "Yellow", "Green" }
        };

        public static string[] HexCodes => ActiveThemeIndex switch
        {
            2 => new[] { "#FF4D4D", "#9B59B6", "#FF9F43", "#00CEC9" },
            3 => new[] { "#945AEB", "#1F61D1", "#FFB82E", "#26D17A" },
            _ => new[] { "#FF2D95", "#00C2FF", "#FFE135", "#00F5A0" }
        };

        public static void SwitchTheme(int themeIndex)
        {
            ActiveThemeIndex = Mathf.Clamp(themeIndex, 1, 3);
            CurrentTheme = ActiveThemeIndex switch
            {
                2 => Theme2Paths,
                3 => Theme3Paths,
                _ => Theme1Paths
            };
            OnThemeChanged?.Invoke();
        }

        /// <summary>从 Theme1/2/3 中随机切换一套（Random.Range(0, 3) → 索引 0~2）</summary>
        public static void SwitchRandomTheme()
        {
            SwitchTheme(Random.Range(0, 3) + 1);
        }

        public static Sprite LoadCrystalSprite(int colorIndex)
        {
            colorIndex = Mathf.Clamp(colorIndex, 0, CurrentTheme.Length - 1);
            return Resources.Load<Sprite>(CurrentTheme[colorIndex]);
        }

        public static Color GetColor(int index)
        {
            index = Mathf.Clamp(index, 0, Sequence.Length - 1);
            return Sequence[index];
        }

        public static Color GetRandomColor()
        {
            return Sequence[Random.Range(0, Sequence.Length)];
        }

        public static Color GetWeightedSpawnColor(Color expectedColor, float expectedWeight = 0.55f)
        {
            if (Random.value < expectedWeight)
                return expectedColor;

            if (Sequence.Length <= 1)
                return expectedColor;

            Color pick;
            var attempts = 0;
            do
            {
                pick = Sequence[Random.Range(0, Sequence.Length)];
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
            var best = 0;
            var bestDist = float.MaxValue;
            for (var i = 0; i < Sequence.Length; i++)
            {
                var d = ColorDistance(color, Sequence[i]);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }
            return best;
        }

        private static Color[] GetColorsForTheme(int themeIndex)
        {
            return themeIndex switch
            {
                2 => Theme2Colors,
                3 => Theme3Colors,
                _ => Theme1Colors
            };
        }

        private static float ColorDistance(Color a, Color b)
        {
            var dr = a.r - b.r;
            var dg = a.g - b.g;
            var db = a.b - b.b;
            return dr * dr + dg * dg + db * db;
        }
    }
}
