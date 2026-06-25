#if GOOGLE_MOBILE_ADS && UNITY_IOS
using System.Collections;
using Unity.Advertisement.IosSupport;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Requests App Tracking Transparency before AdMob initializes (App Store requirement).
    /// </summary>
    public static class IosAppTrackingTransparency
    {
        public static IEnumerator RequestIfNeeded()
        {
            if (!IsSupported())
                yield break;

            var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
            if (status != ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
                yield break;

            // ATT must run while the app is active; give the first frame to finish launch UI.
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            ATTrackingStatusBinding.RequestAuthorizationTracking();

            const float timeoutSeconds = 60f;
            var elapsed = 0f;
            while (elapsed < timeoutSeconds)
            {
                status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
                if (status != ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
                    yield break;

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private static bool IsSupported()
        {
#if UNITY_EDITOR
            return false;
#else
            return Application.platform == RuntimePlatform.IPhonePlayer;
#endif
        }
    }
}
#endif
