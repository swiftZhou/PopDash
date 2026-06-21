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

            EnsureManager<ColorManager>("ColorManager");
            EnsureManager<GameManager>("GameManager");
            EnsureManager<AudioManager>("AudioManager");
            EnsureManager<TouchInputManager>("TouchInputManager");

            var spawner = EnsureManager<BlockSpawner>("BlockSpawner");
            if (blockPrefab != null)
                spawner.SetBlockPrefab(blockPrefab);

            if (FindObjectOfType<UIManager>() == null)
            {
                var uiGo = new GameObject("UIManager");
                uiGo.AddComponent<UIManager>();
            }
        }

        private static T EnsureManager<T>(string objectName) where T : Component
        {
            var existing = FindObjectOfType<T>();
            if (existing != null)
                return existing;

            var parent = GameObject.Find("--- MANAGERS ---");
            if (parent == null)
            {
                parent = new GameObject("--- MANAGERS ---");
            }

            var child = new GameObject(objectName);
            child.transform.SetParent(parent.transform);
            return child.AddComponent<T>();
        }
    }
}
