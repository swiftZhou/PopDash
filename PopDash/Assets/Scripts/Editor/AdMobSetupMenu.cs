#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PopDash.Editor
{
    public static class AdMobSetupMenu
    {
        private const string DefineSymbol = "GOOGLE_MOBILE_ADS";

        [MenuItem("PopDash/Ads/Setup Guide — Real Device Test Ads")]
        public static void ShowSetupGuide()
        {
            var hasDefine = HasGoogleMobileAdsDefine();
            var devBuild = EditorUserBuildSettings.development;
            var pluginInstalled = System.IO.Directory.Exists("Assets/GoogleMobileAds");

            Debug.Log(
                "[PopDash Ads] Setup for Google TEST ads on iPhone\n\n" +
                $"0) Google Mobile Ads plugin: {(pluginInstalled ? "INSTALLED (v11.2.0)" : "NOT FOUND")}\n" +
                "   Assets/GoogleMobileAds/\n\n" +
                "1) SDK define (iOS)\n" +
                $"   GOOGLE_MOBILE_ADS: {(hasDefine ? "ENABLED" : "NOT SET — run Enable menu item")}\n\n" +
                "2) AdMob App ID (already configured)\n" +
                "   Assets → Google Mobile Ads → Settings\n" +
                "   Development builds override to Google test App ID on export.\n\n" +
                "3) Build to iPhone with Development Build ON\n" +
                "   File → Build Settings → check Development Build\n" +
                $"   Current Development Build: {(devBuild ? "ON (test ads)" : "OFF (production ads!)")}\n\n" +
                "4) iOS dependencies (CocoaPods)\n" +
                "   Unity Build 后会自动运行 pod install（AdMobIosPodInstaller）。\n" +
                "   Xcode 必须打开 Unity-iPhone.xcworkspace，不要打开 .xcodeproj！\n" +
                "   若链接报 Undefined symbol: _GAD*，在导出目录手动：pod install\n\n" +
                "5) On device: lose game → Play Again = interstitial\n" +
                "              lose game → Watch Ad to Revive = rewarded\n\n" +
                "6) Before App Store submission\n" +
                "   UNCHECK Development Build → rebuild → uses YOUR real ad units\n\n" +
                $"Test interstitial: {MonetizationSettings.TestInterstitialAdUnitId}\n" +
                $"Test rewarded:     {MonetizationSettings.TestRewardedAdUnitId}\n" +
                $"Prod interstitial: {MonetizationSettings.InterstitialAdUnitId}\n" +
                $"Prod rewarded:     {MonetizationSettings.RewardedAdUnitId}");
        }

        [MenuItem("PopDash/Ads/Enable GOOGLE_MOBILE_ADS (iOS)")]
        public static void EnableGoogleMobileAdsDefine()
        {
            var group = BuildTargetGroup.iOS;
            var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group)
                .Split(';')
                .Select(d => d.Trim())
                .Where(d => !string.IsNullOrEmpty(d))
                .ToList();

            if (defines.Contains(DefineSymbol))
            {
                Debug.Log("[PopDash Ads] GOOGLE_MOBILE_ADS already enabled for iOS.");
                return;
            }

            defines.Add(DefineSymbol);
            PlayerSettings.SetScriptingDefineSymbolsForGroup(group, string.Join(";", defines));
            Debug.Log("[PopDash Ads] Added GOOGLE_MOBILE_ADS to iOS Scripting Define Symbols. Reimport complete.");
        }

        [MenuItem("PopDash/Ads/Use Development Build (Test Ads)")]
        public static void EnableDevelopmentBuild()
        {
            EditorUserBuildSettings.development = true;
            Debug.Log("[PopDash Ads] Development Build ON → next iOS build uses Google TEST ad units.");
        }

        [MenuItem("PopDash/Ads/Use Development Build (Test Ads)", true)]
        private static bool EnableDevelopmentBuildValidate() => !EditorUserBuildSettings.development;

        [MenuItem("PopDash/Ads/Use Release Build (Production Ads)")]
        public static void DisableDevelopmentBuild()
        {
            EditorUserBuildSettings.development = false;
            Debug.Log("[PopDash Ads] Development Build OFF → next iOS build uses YOUR production ad units (for App Store).");
        }

        [MenuItem("PopDash/Ads/Use Release Build (Production Ads)", true)]
        private static bool DisableDevelopmentBuildValidate() => EditorUserBuildSettings.development;

        [MenuItem("PopDash/Ads/Prepare iOS Build (Switch Platform + Help)")]
        public static void PrepareIosBuild()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
            {
                Debug.Log("[PopDash Ads] Switching active platform to iOS (required for iOS Resolver)…");
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
            }

            Debug.Log(
                "[PopDash Ads] iOS AdMob prep\n\n" +
                "1) External Dependency Manager 在顶部菜单栏 Assets 下，不在 Project 窗口里。\n" +
                "2) iOS 没有「Resolve」——Build 到 Xcode 时会自动 pod install 下载 AdMob SDK。\n" +
                "3) 若看不到 External Dependency Manager 子菜单：\n" +
                "   • Unity Hub 安装 iOS Build Support\n" +
                "   • Console 无编译错误\n" +
                "   • Assets → External Dependency Manager → Version Handler → Update\n" +
                "4) 可选：Assets → External Dependency Manager → iOS Resolver → Settings\n" +
                "5) Development Build ✓ → Build → Xcode → 真机运行\n" +
                "6) Game Over → Play Again / Watch Ad to Revive 测广告");

            if (!EditorApplication.ExecuteMenuItem("Assets/External Dependency Manager/iOS Resolver/Settings"))
            {
                Debug.LogWarning(
                    "[PopDash Ads] Could not open iOS Resolver Settings menu. " +
                    "This is OK — dependencies still resolve automatically on iOS Build.");
            }
        }

        [MenuItem("PopDash/Ads/Run pod install on Xcode folder…")]
        public static void RunPodInstallOnFolder()
        {
            var folder = EditorUtility.OpenFolderPanel("Select exported Xcode project folder (contains Podfile)", "", "");
            if (string.IsNullOrEmpty(folder))
                return;

            if (!File.Exists(Path.Combine(folder, "Podfile")))
            {
                Debug.LogError("[PopDash Ads] No Podfile in selected folder.");
                return;
            }

            if (CocoaPodsEnvironment.RunPodInstall(folder, out var output, out var error))
            {
                Debug.Log(
                    "[PopDash Ads] pod install succeeded.\n" +
                    $"Open: {Path.Combine(folder, "Unity-iPhone.xcworkspace")}\n\n{output}");
            }
            else
            {
                var podExe = CocoaPodsEnvironment.ResolvePodExecutable();
                Debug.LogError(CocoaPodsEnvironment.FormatPodInstallFailureHint(folder, podExe, error));
            }
        }

        private static bool HasGoogleMobileAdsDefine()
        {
            return PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.iOS)
                .Split(';')
                .Any(d => d.Trim() == DefineSymbol);
        }
    }
}
#endif
