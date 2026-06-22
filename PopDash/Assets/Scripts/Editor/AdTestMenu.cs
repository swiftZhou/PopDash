#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace PopDash.Editor
{
    public static class AdTestMenu
    {
        [MenuItem("PopDash/Ads/Log Ad Status")]
        public static void LogAdStatus()
        {
            var removed = MonetizationSettings.HasRemovedAds;
            var stub = AdMockOverlay.IsStubMode;
            var playing = Application.isPlaying;
            var managerReady = playing && AdManager.Instance != null;

            Debug.Log(
                "[PopDash Ads] Status\n" +
                $"  Ad mode: {MonetizationSettings.ActiveAdModeLabel}\n" +
                $"  Development Build (Editor): {UnityEditor.EditorUserBuildSettings.development}\n" +
                $"  HasRemovedAds: {removed}\n" +
                $"  Stub / mock UI mode: {stub}\n" +
                $"  AdMob SDK active: {!stub}\n" +
                (managerReady
                    ? $"  Interstitial ready: {AdManager.Instance.IsInterstitialReady}\n" +
                      $"  Rewarded ready: {AdManager.Instance.IsRewardedReady}\n" +
                      $"  Using test units: {AdManager.Instance.UsingTestAdUnits}\n"
                    : "  Enter Play mode to load AdManager.\n") +
                $"  Active interstitial ID: {MonetizationSettings.ActiveInterstitialAdUnitId}\n" +
                $"  Active rewarded ID: {MonetizationSettings.ActiveRewardedAdUnitId}\n" +
                "  Interstitial trigger: Game Over → Play Again\n" +
                "  Rewarded trigger: Game Over → Watch Ad to Revive");
        }

        [MenuItem("PopDash/Ads/Show Mock Interstitial (Play Mode)")]
        public static void ShowMockInterstitial()
        {
            if (MonetizationSettings.HasRemovedAds)
            {
                Debug.Log("[PopDash Ads] Ads removed — interstitial skipped (purchase is working).");
                return;
            }

            AdManager.Instance?.ShowInterstitial(() => Debug.Log("[PopDash Ads] Mock interstitial closed."));
        }

        [MenuItem("PopDash/Ads/Show Mock Interstitial (Play Mode)", true)]
        private static bool ShowMockInterstitialValidate() => Application.isPlaying;

        [MenuItem("PopDash/Ads/Show Mock Rewarded (Play Mode)")]
        public static void ShowMockRewarded()
        {
            if (MonetizationSettings.HasRemovedAds)
            {
                Debug.Log("[PopDash Ads] Ads removed — rewarded skipped.");
                return;
            }

            AdManager.Instance?.ShowRewardedVideo(() => Debug.Log("[PopDash Ads] Mock reward granted."));
        }

        [MenuItem("PopDash/Ads/Show Mock Rewarded (Play Mode)", true)]
        private static bool ShowMockRewardedValidate() => Application.isPlaying;
    }
}
#endif
