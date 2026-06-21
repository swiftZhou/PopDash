using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Mobile device vibration (Android / iOS). Logs on Editor / iOS Simulator for verification.
    /// </summary>
    public static class MobileHaptics
    {
        private const string LogTag = "[PopDash Haptics]";

        public static void PlayBombImpact()
        {
#if UNITY_EDITOR
            if (!Application.isMobilePlatform)
            {
                Debug.Log($"{LogTag} 📳 Bomb haptic triggered (Unity Editor — no vibration). " +
                          "Build & Run on iOS Simulator or device to test further.");
                return;
            }
#endif

#if UNITY_IOS && !UNITY_EDITOR
            if (IsIosSimulator())
            {
                Debug.LogWarning($"{LogTag} 📳 Bomb haptic triggered — iOS Simulator cannot vibrate. " +
                                 "Code path OK; use a real iPhone to feel vibration.");
                return;
            }
#endif

#if UNITY_ANDROID || UNITY_IOS
            if (Application.isMobilePlatform)
            {
                Handheld.Vibrate();
                Debug.Log($"{LogTag} Bomb impact — Handheld.Vibrate() on {SystemInfo.deviceModel}");
            }
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        private static bool IsIosSimulator()
        {
            var model = SystemInfo.deviceModel;
            return model.IndexOf("Simulator", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
#endif
    }
}
