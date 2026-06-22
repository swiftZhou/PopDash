using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 确保场景中存在所有管理器；挂到任意物体或经菜单 PopDash → Setup Game Scene 自动创建
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private Block blockPrefab;

        private void Awake()
        {
            GameTheme.ApplyCameraBackground(Camera.main);

            var managersRoot = EnsureManagersRoot();

            EnsureManager<ColorManager>(managersRoot, "ColorManager");
            EnsureManager<GameManager>(managersRoot, "GameManager");
            EnsureManager<AudioManager>(managersRoot, "AudioManager");
            EnsureManager<TouchInputManager>(managersRoot, "TouchInputManager");
            EnsureManager<AdManager>(managersRoot, "AdManager");
            EnsureManager<IAPManager>(managersRoot, "IAPManager");

            var spawner = EnsureManager<BlockSpawner>(managersRoot, "BlockSpawner");
            if (blockPrefab != null)
                spawner.SetBlockPrefab(blockPrefab);

            if (FindObjectOfType<UIManager>() == null)
            {
                var uiGo = new GameObject("UIManager");
                uiGo.AddComponent<UIManager>();
            }
        }

        private static GameObject EnsureManagersRoot()
        {
            var root = GameObject.Find("--- MANAGERS ---");
            if (root == null)
                root = new GameObject("--- MANAGERS ---");

            if (root.transform.parent != null)
                root.transform.SetParent(null);

            DontDestroyOnLoad(root);
            return root;
        }

        private static T EnsureManager<T>(GameObject parent, string objectName) where T : Component
        {
            var existing = FindObjectOfType<T>();
            if (existing != null)
                return existing;

            var child = new GameObject(objectName);
            child.transform.SetParent(parent.transform);
            return child.AddComponent<T>();
        }
    }
}
