#if UNITY_EDITOR && UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PopDash.Editor
{
    /// <summary>
    /// After Unity exports an iOS project, runs `pod install` so Google Mobile Ads SDK is linked.
    /// Open the generated .xcworkspace in Xcode — not .xcodeproj.
    /// </summary>
    public class AdMobIosPodInstaller : IPostprocessBuildWithReport
    {
        public int callbackOrder => 100;

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
                return;

            var projectPath = report.summary.outputPath;
            var podfilePath = Path.Combine(projectPath, "Podfile");
            if (!File.Exists(podfilePath))
            {
                Debug.LogWarning("[PopDash Ads] No Podfile found — Google Mobile Ads iOS pods were not generated.");
                return;
            }

            if (IosSimulatorBuildSupport.IsSimulatorSdk())
            {
                IosSimulatorBuildSupport.StripAdMobPodsFromPodfile(projectPath);
                IosSimulatorBuildSupport.RemoveUnityPluginLibraryFromXcode(projectPath);
                Debug.Log("[PopDash] iOS Simulator build: AdMob stripped — running pod install without Google ads.");
            }

            if (!CocoaPodsEnvironment.RunPodInstall(projectPath, out var output, out var error))
            {
                var podExe = CocoaPodsEnvironment.ResolvePodExecutable();
                Debug.LogError(CocoaPodsEnvironment.FormatPodInstallFailureHint(projectPath, podExe, error));
                return;
            }

            var workspacePath = Path.Combine(projectPath, "Unity-iPhone.xcworkspace");
            Debug.Log(
                "[PopDash Ads] pod install complete.\n" +
                "IMPORTANT: Open this file in Xcode (NOT .xcodeproj):\n" +
                $"  {workspacePath}\n\n{output}");
        }
    }
}
#endif
