namespace PopDash
{
    /// <summary>
    /// AdMob / IAP IDs and PlayerPrefs keys. Replace placeholders before App Store release.
    /// </summary>
    public static class MonetizationSettings
    {
        public const string RemovedAdsPrefsKey = "HasRemovedAds";

        public const string RemoveAdsProductId = "com.popdash.removeads";

        /// <summary>AdMob App ID (ca-app-pub-xxx~yyy). Used in Release / App Store builds.</summary>
        public const string AdMobAppId = "ca-app-pub-9762883354304198~6534006371";

        /// <summary>Google sample App ID — safe for Development builds on device.</summary>
        public const string TestAdMobAppId = "ca-app-pub-3940256099942544~1458002511";

        /// <summary>Interstitial — production</summary>
        public const string InterstitialAdUnitId = "ca-app-pub-9762883354304198/8728658947";

        /// <summary>Rewarded — production</summary>
        public const string RewardedAdUnitId = "ca-app-pub-9762883354304198/8667169524";

        /// <summary>Google official test ad units — Development builds only.</summary>
        public const string TestInterstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910";

        public const string TestRewardedAdUnitId = "ca-app-pub-3940256099942544/1712485313";

        /// <summary>
        /// Development Build / Editor → Google test ads.
        /// Release build (提审包) → your real AdMob units.
        /// </summary>
        public static bool UseGoogleTestAdUnits
        {
            get
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                return true;
#else
                return false;
#endif
            }
        }

        public static string ActiveAdMobAppId =>
            UseGoogleTestAdUnits ? TestAdMobAppId : AdMobAppId;

        public static string ActiveInterstitialAdUnitId =>
            UseGoogleTestAdUnits ? TestInterstitialAdUnitId : InterstitialAdUnitId;

        public static string ActiveRewardedAdUnitId =>
            UseGoogleTestAdUnits ? TestRewardedAdUnitId : RewardedAdUnitId;

        public static string ActiveAdModeLabel =>
            UseGoogleTestAdUnits ? "Google TEST (Development)" : "PRODUCTION (Release)";

        public const string PrivacyPolicyUrl =
            "https://swiftzhou.github.io/PopDash/privacy-policy.html";

        public static bool HasRemovedAds =>
            UnityEngine.PlayerPrefs.GetInt(RemovedAdsPrefsKey, 0) == 1;

        public static void SetAdsRemoved(bool removed)
        {
            UnityEngine.PlayerPrefs.SetInt(RemovedAdsPrefsKey, removed ? 1 : 0);
            UnityEngine.PlayerPrefs.Save();
        }
    }
}
