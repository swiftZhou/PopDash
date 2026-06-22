#if UNITY_EDITOR && UNITY_IOS
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace PopDash.Editor
{
    /// <summary>
    /// Google Mobile Ads ships unity-plugin-library.a for physical iOS devices only.
    /// Simulator SDK exports fail to link unless we strip AdMob native bits for screenshot builds.
    /// </summary>
    public class IosSimulatorBuildSupport : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        private const string GoogleAdsDefine = "GOOGLE_MOBILE_ADS";
        private const string PluginLibraryPath = "Assets/Plugins/iOS/unity-plugin-library.a";
        private const string PluginLibraryBackup = "Assets/Plugins/iOS/unity-plugin-library.a~simulator-off";
        private const string LinkXmlPath = "Assets/GoogleMobileAds/link.xml";
        private const string LinkXmlBackup = "Assets/GoogleMobileAds/link.xml~simulator-off";
        private const string SavedDefinesKey = "PopDash.IosSimulatorBuild.SavedDefines";

        private static bool _active;

        public int callbackOrder => -50;

        [InitializeOnLoadMethod]
        private static void RecoverFromInterruptedBuild()
        {
            if (!File.Exists(PluginLibraryBackup) && !File.Exists(LinkXmlBackup))
                return;

            RestoreEditorAssets(force: true);
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS || !IsSimulatorSdk())
                return;

            _active = true;

            var savedDefines = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.iOS);
            EditorPrefs.SetString(SavedDefinesKey, savedDefines);

            var defines = savedDefines
                .Split(';')
                .Select(d => d.Trim())
                .Where(d => !string.IsNullOrEmpty(d) && d != GoogleAdsDefine)
                .ToList();
            PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.iOS, string.Join(";", defines));

            MoveAside(PluginLibraryPath, PluginLibraryBackup);
            MoveAside(LinkXmlPath, LinkXmlBackup);
            AssetDatabase.Refresh();

            Debug.LogWarning(
                "[PopDash] iOS Simulator build: AdMob native plugin disabled for this export.\n" +
                "Ads and IAP will be stubbed — use this build only for App Store screenshots.\n" +
                "Switch Target SDK back to Device SDK before submitting to App Store.");
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
                return;

            RestoreEditorAssets(force: false);
        }

        private static void RestoreEditorAssets(bool force)
        {
            if (!force && !_active)
                return;

            _active = false;

            if (EditorPrefs.HasKey(SavedDefinesKey))
            {
                PlayerSettings.SetScriptingDefineSymbolsForGroup(
                    BuildTargetGroup.iOS,
                    EditorPrefs.GetString(SavedDefinesKey));
                EditorPrefs.DeleteKey(SavedDefinesKey);
            }

            MoveAside(PluginLibraryBackup, PluginLibraryPath);
            MoveAside(LinkXmlBackup, LinkXmlPath);
            AssetDatabase.Refresh();
        }

        internal static bool IsSimulatorSdk() =>
            PlayerSettings.iOS.sdkVersion == iOSSdkVersion.SimulatorSDK;

        internal static void StripAdMobPodsFromPodfile(string projectPath)
        {
            var podfilePath = Path.Combine(projectPath, "Podfile");
            if (!File.Exists(podfilePath))
                return;

            var lines = File.ReadAllLines(podfilePath);
            var filtered = lines
                .Where(line =>
                    !line.Contains("Google-Mobile-Ads-SDK") &&
                    !line.Contains("GoogleUserMessagingPlatform"))
                .ToArray();

            if (filtered.Length == lines.Length)
                return;

            File.WriteAllLines(podfilePath, filtered);
            Debug.Log("[PopDash] iOS Simulator build: removed Google Mobile Ads pods from Podfile.");
        }

        internal static void RemoveUnityPluginLibraryFromXcode(string projectPath)
        {
            var pbxPath = PBXProject.GetPBXProjectPath(projectPath);
            if (!File.Exists(pbxPath))
                return;

            var pbx = new PBXProject();
            pbx.ReadFromFile(pbxPath);

            var frameworkTarget = pbx.GetUnityFrameworkTargetGuid();
            var mainTarget = pbx.GetUnityMainTargetGuid();
            RemovePluginLibraryLink(pbx, frameworkTarget);
            RemovePluginLibraryLink(pbx, mainTarget);

            pbx.WriteToFile(pbxPath);
            Debug.Log("[PopDash] iOS Simulator build: removed unity-plugin-library.a from Xcode link phase.");
        }

        private static void RemovePluginLibraryLink(PBXProject pbx, string targetGuid)
        {
            if (string.IsNullOrEmpty(targetGuid))
                return;

            var fileGuid = pbx.FindFileGuidByProjectPath("Libraries/Plugins/iOS/unity-plugin-library.a");
            if (string.IsNullOrEmpty(fileGuid))
                return;

            pbx.RemoveFileFromBuild(targetGuid, fileGuid);
        }

        private static void MoveAside(string from, string to)
        {
            if (!File.Exists(from))
                return;

            if (File.Exists(to))
                File.Delete(to);

            File.Move(from, to);

            var metaFrom = from + ".meta";
            var metaTo = to + ".meta";
            if (File.Exists(metaFrom))
            {
                if (File.Exists(metaTo))
                    File.Delete(metaTo);
                File.Move(metaFrom, metaTo);
            }
        }
    }
}
#endif
