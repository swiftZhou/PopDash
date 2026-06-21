using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 音效管理：正确点击 / 错误点击
    /// 将 MP3 拖入 Inspector 对应字段即可
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("音效（从 Pixabay 等免费库下载 MP3 后拖入）")]
        [SerializeField] private AudioClip correctClip;
        [SerializeField] private AudioClip wrongClip;

        [Header("音量")]
        [Range(0f, 1f)]
        [SerializeField] private float correctVolume = 0.8f;
        [Range(0f, 1f)]
        [SerializeField] private float wrongVolume = 1f;

        private AudioSource _source;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
        }

        public void PlayCorrectSound()
        {
            if (correctClip != null)
                _source.PlayOneShot(correctClip, correctVolume);
        }

        public void PlayWrongSound()
        {
            if (wrongClip != null)
                _source.PlayOneShot(wrongClip, wrongVolume);
        }
    }
}
