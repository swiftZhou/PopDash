#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PopDash.Editor
{
    public static class AppIconSetupMenu
    {
        [MenuItem("PopDash/Apply App Icon (iOS)")]
        public static void ApplyIosAppIcon()
        {
            if (!AppIconSetupHelper.TryApplyIosAppIcon(out var error))
            {
                Debug.LogError($"[PopDash] {error}");
                return;
            }

            AssetDatabase.SaveAssets();

            Debug.Log(
                "[PopDash] iOS app icon applied from AppIcon1024.png.\n" +
                "Verify: Edit → Project Settings → Player → iPhone → Icon.\n" +
                "Rebuild iOS to see the icon on device / App Store Connect.");
        }

        [MenuItem("PopDash/Apply App Icon (iOS)", true)]
        private static bool ApplyIosAppIconValidate() =>
            AssetDatabase.LoadAssetAtPath<Texture2D>(AppIconSetupHelper.IconPath) != null;
    }

    /// <summary>
    /// Ensures iOS app icons are assigned before every build export.
    /// </summary>
    public class AppIconBuildPreprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
                return;

            if (!AppIconSetupHelper.TryApplyIosAppIcon(out var error))
                Debug.LogWarning($"[PopDash] App icon not applied before build: {error}");
            else
                Debug.Log("[PopDash] iOS app icon applied automatically before build.");
        }
    }

    internal static class AppIconSetupHelper
    {
        internal const string IconPath = "Assets/Art/AppIcon/AppIcon1024.png";

        internal static bool TryApplyIosAppIcon(out string error)
        {
            error = null;
            var source = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (source == null)
            {
                error = $"App icon not found at {IconPath}.";
                return false;
            }

            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.iOS))
            {
                var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.iOS, kind);
                if (icons == null || icons.Length == 0)
                    continue;

                foreach (var icon in icons)
                    icon.SetTextures(new[] { source });

                PlayerSettings.SetPlatformIcons(NamedBuildTarget.iOS, kind, icons);
            }

            return true;
        }
    }
}
#endif
