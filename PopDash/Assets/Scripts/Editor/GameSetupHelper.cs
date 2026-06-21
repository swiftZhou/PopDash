#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace PopDash.Editor
{
    /// <summary>
    /// 菜单：PopDash → Create White Square Sprite
    /// 一键生成方块用的白色正方形 Sprite
    /// </summary>
    public static class GameSetupHelper
    {
        private const string SpritePath = "Assets/Sprites/BlockSquare.png";

        [MenuItem("PopDash/Create Block Square Sprite")]
        public static void CreateBlockSquareSprite()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Sprites"))
                AssetDatabase.CreateFolder("Assets", "Sprites");

            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();

            var png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            System.IO.File.WriteAllBytes(SpritePath, png);
            AssetDatabase.Refresh();

            var importer = AssetImporter.GetAtPath(SpritePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 64;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }

            Debug.Log($"[PopDash] 方块 Sprite 已创建: {SpritePath}");
        }

        [MenuItem("PopDash/Create Color Materials")]
        public static void CreateColorMaterials()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materials"))
                AssetDatabase.CreateFolder("Assets", "Materials");

            CreateSpriteMaterial("Mat_Red",    GameColors.Red,    GameColors.HexCodes[0]);
            CreateSpriteMaterial("Mat_Blue",   GameColors.Blue,   GameColors.HexCodes[1]);
            CreateSpriteMaterial("Mat_Yellow", GameColors.Yellow, GameColors.HexCodes[2]);
            CreateSpriteMaterial("Mat_Green",  GameColors.Green,  GameColors.HexCodes[3]);

            AssetDatabase.SaveAssets();
            Debug.Log("[PopDash] 四色 Material 已创建到 Assets/Materials/");
        }

        private static void CreateSpriteMaterial(string name, Color color, string hex)
        {
            string path = $"Assets/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default")
                          ?? Shader.Find("Sprites/Default");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            EditorUtility.SetDirty(mat);
            Debug.Log($"  {name} → {hex}");
        }
    }
}
#endif
