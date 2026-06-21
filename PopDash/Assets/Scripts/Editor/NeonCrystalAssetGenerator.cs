#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PopDash.Editor
{
    public static class NeonCrystalAssetGenerator
    {
        private const string CrystalFolder = "Assets/Resources/Crystals";
        private const string FontFolder = "Assets/Resources/Fonts";

        [MenuItem("PopDash/Generate Neon Crystal Assets")]
        public static void GenerateAll()
        {
            EnsureFolder(CrystalFolder);
            EnsureFolder(FontFolder);

            SaveCrystal("pink_crystal", 0);
            SaveCrystal("blue_crystal", 1);
            SaveCrystal("yellow_crystal", 2);
            SaveCrystal("green_crystal", 3);

            AssetDatabase.Refresh();
            Debug.Log("[PopDash] Neon Crystal procedural sprites saved to Resources/Crystals/.\n" +
                      "Replace with AI art (same filenames). Import Poppins TMP to Resources/Fonts/.");
        }

        [MenuItem("PopDash/Neon Crystal — Import Guide")]
        public static void ShowImportGuide()
        {
            EditorUtility.DisplayDialog(
                "Neon Crystal — Assets to Import",
                "1. CRYSTAL BLOCKS (optional, replaces procedural gems)\n" +
                "   Folder: Assets/Resources/Crystals/\n" +
                "   Files: pink_crystal, blue_crystal, yellow_crystal, green_crystal\n" +
                "   Texture Type: Sprite (2D), Alpha Is Transparency ON\n\n" +
                "2. FONT (already downloaded)\n" +
                "   TTF files are in Assets/Resources/Fonts/\n" +
                "   Menu: PopDash → Generate Poppins TMP Fonts\n" +
                "   (auto-runs once when Unity recompiles scripts)\n\n" +
                "3. PLAY\n" +
                "   Delete old Canvas in Hierarchy, then Press Play.",
                "OK");
        }

        private static void SaveCrystal(string fileName, int colorIndex)
        {
            var path = $"{CrystalFolder}/{fileName}.png";
            var sprite = NeonCrystalSprites.GetCrystalSprite(colorIndex);

            var tex = sprite.texture;
            File.WriteAllBytes(path, tex.EncodeToPNG());

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 64;
                importer.alphaIsTransparency = true;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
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
