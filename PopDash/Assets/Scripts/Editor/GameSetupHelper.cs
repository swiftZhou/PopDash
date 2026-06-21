#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PopDash.Editor
{
    /// <summary>
    /// PopDash 编辑器快捷菜单
    /// </summary>
    public static class GameSetupHelper
    {
        private const string SpritePath = "Assets/Sprites/BlockSquare.png";
        private const string BlockPrefabPath = "Assets/Prefabs/Block.prefab";

        [MenuItem("PopDash/Setup Game Scene")]
        public static void SetupGameScene()
        {
            EnsureBlockPrefabExists();

            var managers = GameObject.Find("--- MANAGERS ---") ?? new GameObject("--- MANAGERS ---");

            EnsureComponent<ColorManager>(managers.transform, "ColorManager");
            EnsureComponent<GameManager>(managers.transform, "GameManager");
            EnsureComponent<AudioManager>(managers.transform, "AudioManager");
            EnsureComponent<TouchInputManager>(managers.transform, "TouchInputManager");

            var spawner = EnsureComponent<BlockSpawner>(managers.transform, "BlockSpawner");
            var blockPrefab = AssetDatabase.LoadAssetAtPath<Block>(BlockPrefabPath);
            if (blockPrefab != null)
            {
                var so = new SerializedObject(spawner);
                so.FindProperty("blockPrefab").objectReferenceValue = blockPrefab;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            if (Object.FindObjectOfType<UIManager>() == null)
            {
                var uiGo = new GameObject("UIManager");
                uiGo.AddComponent<UIManager>();
            }

            var bootstrap = Object.FindObjectOfType<GameBootstrap>();
            if (bootstrap == null)
            {
                bootstrap = managers.AddComponent<GameBootstrap>();
            }
            if (blockPrefab != null)
            {
                var so = new SerializedObject(bootstrap);
                so.FindProperty("blockPrefab").objectReferenceValue = blockPrefab;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            SetupCamera();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[PopDash] Scene ready. Press Play → TAP TO START.");
        }

        private static void EnsureBlockPrefabExists()
        {
            if (AssetDatabase.LoadAssetAtPath<Block>(BlockPrefabPath) != null)
                return;

            if (AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath) == null)
                CreateBlockSquareSprite();

            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
            var go = new GameObject("Block");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<BlockFall>();
            go.AddComponent<BlockBreath>();
            go.AddComponent<Block>();

            PrefabUtility.SaveAsPrefabAsset(go, BlockPrefabPath);
            Object.DestroyImmediate(go);
            AssetDatabase.SaveAssets();
            Debug.Log($"[PopDash] 已自动创建 Block 预制体: {BlockPrefabPath}");
        }

        private static T EnsureComponent<T>(Transform parent, string name) where T : Component
        {
            var existingInScene = Object.FindObjectOfType<T>();
            if (existingInScene != null)
                return existingInScene;

            var existing = parent.Find(name);
            if (existing != null && existing.TryGetComponent(out T comp))
                return comp;

            if (existing != null)
                return existing.gameObject.AddComponent<T>();

            var go = new GameObject(name);
            go.transform.SetParent(parent);
            return go.AddComponent<T>();
        }

        private static void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
                return;

            cam.orthographic = true;
            cam.orthographicSize = 5f;
            GameTheme.ApplyCameraBackground(cam);

            if (cam.GetComponent<CameraShake>() == null)
                cam.gameObject.AddComponent<CameraShake>();
        }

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

            CreateSpriteMaterial("Mat_Pink",   GameColors.Pink,   GameColors.HexCodes[0]);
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
