#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PopDash.Editor
{
    public static class NeonCrystalAssetGenerator
    {
        private const string Theme1Folder = "Assets/Resources/Crystals/Theme1";
        private const string FontFolder = "Assets/Resources/Fonts";

        [MenuItem("PopDash/Generate Neon Crystal Assets")]
        public static void GenerateAll()
        {
            EnsureFolder(Theme1Folder);
            EnsureFolder(FontFolder);

            AssetDatabase.Refresh();
            Debug.Log("[PopDash] Crystal sprites live under Resources/Crystals/Theme1 and Theme2.\n" +
                      "Replace PNGs in those folders with AI art (same filenames).");
        }

        [MenuItem("PopDash/Neon Crystal — Import Guide")]
        public static void ShowImportGuide()
        {
            EditorUtility.DisplayDialog(
                "Neon Crystal — Assets to Import",
                "1. CRYSTAL BLOCKS\n" +
                "   Theme1: Assets/Resources/Crystals/Theme1/\n" +
                "   pink_crystal, blue_crystal, yellow_crystal, green_crystal\n\n" +
                "   Theme2: Assets/Resources/Crystals/Theme2/\n" +
                "   red_crystal, purple_crystal, orange_crystal, cyan_crystal\n\n" +
                "   Theme3: Assets/Resources/Crystals/Theme3/\n" +
                "   violet_crystal, deep_blue_crystal, amber_crystal, emerald_crystal\n" +
                "   Texture Type: Sprite (2D), Alpha Is Transparency ON\n\n" +
                "2. FONT\n" +
                "   TTF files are in Assets/Resources/Fonts/\n" +
                "   Menu: PopDash → Generate Poppins TMP Fonts\n\n" +
                "3. PLAY\n" +
                "   Delete old Canvas in Hierarchy, then Press Play.",
                "OK");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif
