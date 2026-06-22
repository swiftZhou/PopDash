#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace PopDash.Editor
{
    /// <summary>
    /// Editor helpers for testing remove-ads IAP without rebuilding to device every time.
    /// </summary>
    public static class IAPTestMenu
    {
        [MenuItem("PopDash/IAP/Reset Purchase State")]
        public static void ResetPurchaseState()
        {
            MonetizationSettings.SetAdsRemoved(false);
            Debug.Log("[PopDash IAP] HasRemovedAds cleared. Enter Play mode again to test a fresh purchase flow.");
        }

        [MenuItem("PopDash/IAP/Simulate Purchase (Play Mode Only)")]
        public static void SimulatePurchase()
        {
            if (IAPManager.Instance == null)
            {
                Debug.LogWarning("[PopDash IAP] IAPManager not found. Is the game running?");
                return;
            }

            IAPManager.Instance.DebugSimulatePurchase();
        }

        [MenuItem("PopDash/IAP/Simulate Purchase (Play Mode Only)", true)]
        private static bool SimulatePurchaseValidate() => Application.isPlaying;

        [MenuItem("PopDash/IAP/Log IAP Status")]
        public static void LogIapStatus()
        {
            var purchased = MonetizationSettings.HasRemovedAds;
            var playing = Application.isPlaying;
            var managerReady = playing && IAPManager.Instance != null;
            var initialized = managerReady && IAPManager.Instance.IsInitialized;

            Debug.Log(
                "[PopDash IAP] Status\n" +
                $"  Product ID: {MonetizationSettings.RemoveAdsProductId}\n" +
                $"  HasRemovedAds (PlayerPrefs): {purchased}\n" +
                $"  Play Mode: {playing}\n" +
                $"  IAPManager present: {managerReady}\n" +
                $"  Store initialized: {initialized}\n" +
                (managerReady ? $"  Localized price: {IAPManager.Instance.GetRemoveAdsPriceString()}\n" : "") +
                "  Editor: Settings → Remove Ads triggers Unity Fake Store UI.\n" +
                "  Device: use App Store / Google Play sandbox account.");
        }

        [MenuItem("PopDash/IAP/Open IAP Catalog Window")]
        public static void OpenIapCatalog()
        {
            EditorApplication.ExecuteMenuItem("Window/Unity IAP/IAP Catalog");
        }
    }
}
#endif
