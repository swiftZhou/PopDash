namespace PopDash
{
    /// <summary>
    /// UI copy (English — overseas market)
    /// </summary>
    public static class UITexts
    {
        public static string GameTitle => "POP DASH";

        public static string TapToStart => "TAP TO START";

        public static string HowToPlay =>
            "Tap blocks in order:\nPink → Blue → Yellow → Green";

        public static string Score(int value) => $"Score: {value}";

        public static string HighScore(int value) => $"Best: {value}";

        public static string NextLabel => "NEXT";

        public static string NextColor(string colorName) => colorName;

        public static string FinalScore(int value) => $"Final Score: {value}";

        public static string BeatPercent(int percent) => $"You beat {percent}% of players";

        public static string NewHighScore => "New Record!";

        public static string RestartButton => "Play Again";

        public static string SpeedUp => "Speed Up!";

        public static string Perfect => "Perfect!";

        public static string Miss => "Miss!";

        public static string MissLife => "Miss! -1 Life";

        public static string ComboMultiplier(int value) => $"x{value}";

        public static string DualModeClear(int bonus) => $"Dual Mode Clear! +{bonus}";

        public static string DualModeLabel => "DUAL";

        public static string SoundOn => "Sound: ON";

        public static string SoundOff => "Sound: OFF";

        public static string ColorName(int index)
        {
            if (index < 0 || index >= GameColors.EnglishNames.Length)
                return "?";

            return GameColors.EnglishNames[index];
        }
    }
}
