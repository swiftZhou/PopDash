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

        /// <summary>Main menu best score — white label, purple value.</summary>
        public static string HighScoreRich(int value) =>
            $"<color=#FFFFFF>Best: </color><color=#7B61FF>{value}</color>";

        public static string NextLabel => "NEXT";

        public static string NextColor(string colorName) => colorName;

        public static string FinalScore(int value) => $"Final Score: {value}";

        public static string BeatPercent(int percent) => $"You beat {percent}% of players";

        public static string NewHighScore => "New Record!";

        public static string RestartButton => "Play Again";

        public static string LoadingAd => "Loading ad…";

        public static string AdUnavailable =>
            "Ad unavailable. Check network and try again.";

        public static string SpeedUp => "Speed Up!";

        public static string Perfect => "Perfect!";

        public static string Miss => "Miss!";

        public static string MissLife => "Miss! -1 Life";

        public static string ComboMultiplier(int value) => $"x{value}";

        public static string DualModeClear(int bonus) => $"Dual Mode Clear! +{bonus}";

        public static string DualModeLabel => "DUAL";

        public static string SoundOn => "Sound: ON";

        public static string SoundOff => "Sound: OFF";

        public static string Settings => "Settings";

        public static string WatchAdToRevive => "Watch Ad to Revive";

        public static string RemoveAds => "Remove Ads";

        public static string RemoveAdsPriceFallback => "$1.99";

        public static string RemoveAdsButton(string price) => $"Remove Ads ({price})";

        public static string PrivacyPolicy => "Privacy Policy";

        public static string AdsRemoved => "Ads Removed";

        public static string PurchasedCelebration => "Purchased";

        public static string PurchasedWithPrice(string price) => $"Purchased ({price})";

        public static string RestorePurchases => "Restore Purchases";

        public static string Close => "Close";

        public static string SettingsTitle => "Settings";

        public static string RemoveAdsSubtitle =>
            "Remove all ads permanently for a one-time purchase.";

        public static string ProcessingPurchase => "Processing purchase…";

        public static string PurchaseFailed => "Purchase could not be completed.";

        public static string PurchaseCancelled => "Purchase cancelled.";

        public static string StoreUnavailable => "Store unavailable. Try again later.";

        public static string ProductUnavailable => "Product unavailable. Try again later.";

        public static string PurchaseSucceeded => "Ads removed. Thank you!";

        public static string ColorName(int index)
        {
            if (index < 0 || index >= GameColors.EnglishNames.Length)
                return "?";

            return GameColors.EnglishNames[index];
        }
    }
}
