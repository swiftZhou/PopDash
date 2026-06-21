#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace PopDash.Editor
{
    [InitializeOnLoad]
    public static class PoppinsFontGenerator
    {
        private const string FontFolder = "Assets/Resources/Fonts";
        private const string BoldSdf = FontFolder + "/Poppins-Bold SDF.asset";

        static PoppinsFontGenerator()
        {
            EditorApplication.delayCall += TryAutoGenerate;
        }

        private static void TryAutoGenerate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldSdf) != null)
                return;

            if (!File.Exists(Path.Combine(Application.dataPath, "Resources/Fonts/Poppins-Bold.ttf")))
                return;

            Generate(silent: true);
        }

        [MenuItem("PopDash/Generate Poppins TMP Fonts")]
        public static void GenerateFromMenu() => Generate(silent: false);

        private static void Generate(bool silent)
        {
            EnsureFontImport($"{FontFolder}/Poppins-Bold.ttf");
            EnsureFontImport($"{FontFolder}/Poppins-SemiBold.ttf");

            GenerateFontAsset($"{FontFolder}/Poppins-Bold.ttf", $"{FontFolder}/Poppins-Bold SDF.asset");
            GenerateFontAsset($"{FontFolder}/Poppins-SemiBold.ttf", $"{FontFolder}/Poppins-SemiBold SDF.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!silent)
                Debug.Log("[PopDash] Poppins TMP fonts ready: Resources/Fonts/Poppins-Bold SDF.asset");
        }

        private static void EnsureFontImport(string ttfPath)
        {
            var importer = AssetImporter.GetAtPath(ttfPath) as TrueTypeFontImporter;
            if (importer == null)
                return;

            importer.includeFontData = true;
            importer.fontRenderingMode = FontRenderingMode.Smooth;
            importer.SaveAndReimport();
        }

        private static void GenerateFontAsset(string ttfPath, string outAssetPath)
        {
            var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
            {
                Debug.LogError($"[PopDash] Font not found: {ttfPath}");
                return;
            }

            if (File.Exists(outAssetPath))
                AssetDatabase.DeleteAsset(outAssetPath);

            var fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont,
                90,
                9,
                GlyphRenderMode.SDFAA,
                2048,
                2048,
                AtlasPopulationMode.Dynamic,
                true);

            if (fontAsset == null)
            {
                Debug.LogError($"[PopDash] Failed to create TMP font asset for {ttfPath}");
                return;
            }

            fontAsset.name = Path.GetFileNameWithoutExtension(outAssetPath);
            AssetDatabase.CreateAsset(fontAsset, outAssetPath);

            if (fontAsset.atlasTextures != null)
            {
                for (var i = 0; i < fontAsset.atlasTextures.Length; i++)
                {
                    var tex = fontAsset.atlasTextures[i];
                    if (tex == null)
                        continue;

                    tex.name = fontAsset.name + " Atlas";
                    AssetDatabase.AddObjectToAsset(tex, fontAsset);
                }
            }

            if (fontAsset.material != null)
            {
                fontAsset.material.name = fontAsset.name + " Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            fontAsset.creationSettings = new FontAssetCreationSettings
            {
                sourceFontFileGUID = AssetDatabase.AssetPathToGUID(ttfPath),
                pointSize = fontAsset.faceInfo.pointSize,
                padding = fontAsset.atlasPadding,
                atlasWidth = fontAsset.atlasWidth,
                atlasHeight = fontAsset.atlasHeight,
                renderMode = (int)GlyphRenderMode.SDFAA,
                characterSetSelectionMode = 7
            };

            EditorUtility.SetDirty(fontAsset);
        }
    }
}
#endif
