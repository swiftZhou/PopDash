#if UNITY_EDITOR && UNITY_IOS
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace PopDash.Editor
{
    /// <summary>
    /// Writes GADApplicationIdentifier to Info.plist — test App ID for Development builds,
    /// your real AdMob App ID for Release / App Store builds.
    /// </summary>
    public class AdMobPlistPostProcessor : IPostprocessBuildWithReport
    {
        public int callbackOrder => 999;

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
                return;

            if (IosSimulatorBuildSupport.IsSimulatorSdk())
                return;

            var useTestAds = report.summary.options.HasFlag(BuildOptions.Development);
            var appId = useTestAds
                ? MonetizationSettings.TestAdMobAppId
                : MonetizationSettings.AdMobAppId;

            var plistPath = report.summary.outputPath + "/Info.plist";
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetString("GADApplicationIdentifier", appId);

            if (!plist.root.values.ContainsKey("NSUserTrackingUsageDescription"))
            {
                plist.root.SetString(
                    "NSUserTrackingUsageDescription",
                    "This allows us to show relevant ads and support the free version of Pop Dash.");
            }

            plist.WriteToFile(plistPath);

            Debug.Log(
                $"[PopDash Ads] Info.plist GADApplicationIdentifier = {appId}\n" +
                $"  Mode: {(useTestAds ? "Google TEST (Development Build)" : "PRODUCTION (Release Build)")}");
        }
    }
}
#endif
