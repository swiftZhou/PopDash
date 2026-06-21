using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// SFX / BGM from Resources/Audio/*.mp3, with pitch variation on taps.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public const string SoundEnabledKey = "PopDash_SoundEnabled";

        private const string PopPath        = "Audio/pop";
        private const string CoinPath       = "Audio/coin";
        private const string GameOverPath   = "Audio/gameover";
        private const string RetroLoopPath  = "Audio/retro_loop";

        public static AudioManager Instance { get; private set; }

        [Header("Loaded from Resources/Audio/ (override in Inspector if needed)")]
        [SerializeField] private AudioClip correctClip;
        [SerializeField] private AudioClip coinClip;
        [SerializeField] private AudioClip wrongClip;
        [SerializeField] private AudioClip bgmClip;

        [Header("Volume")]
        [Range(0f, 1f)]
        [SerializeField] private float correctVolume = 0.85f;
        [Range(0f, 1f)]
        [SerializeField] private float coinVolume = 0.9f;
        [Range(0f, 1f)]
        [SerializeField] private float wrongVolume = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float bgmVolume = 0.22f;

        [Header("Tap pitch variation")]
        [SerializeField] private float pitchMin = 0.9f;
        [SerializeField] private float pitchMax = 1.1f;

        private AudioSource _sfxSource;
        private AudioSource _bgmSource;
        private bool _soundEnabled = true;

        public bool SoundEnabled => _soundEnabled;

        public event System.Action<bool> OnSoundToggled;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _sfxSource = GetComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
            _bgmSource.volume = bgmVolume;

            LoadAudioClips();
            _soundEnabled = PlayerPrefs.GetInt(SoundEnabledKey, 1) == 1;
        }

        private void Start()
        {
            ApplyBgmState();
        }

        private void LoadAudioClips()
        {
            if (correctClip == null)
                correctClip = Resources.Load<AudioClip>(PopPath);
            if (coinClip == null)
                coinClip = Resources.Load<AudioClip>(CoinPath);
            if (wrongClip == null)
                wrongClip = Resources.Load<AudioClip>(GameOverPath);
            if (bgmClip == null)
                bgmClip = Resources.Load<AudioClip>(RetroLoopPath);

            if (correctClip == null)
                Debug.LogWarning($"[AudioManager] Missing Resources/{PopPath}.mp3");
            if (coinClip == null)
                Debug.LogWarning($"[AudioManager] Missing Resources/{CoinPath}.mp3");
            if (wrongClip == null)
                Debug.LogWarning($"[AudioManager] Missing Resources/{GameOverPath}.mp3");
            if (bgmClip == null)
                Debug.LogWarning($"[AudioManager] Missing Resources/{RetroLoopPath}.mp3");
        }

        public void SetSoundEnabled(bool enabled)
        {
            _soundEnabled = enabled;
            PlayerPrefs.SetInt(SoundEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplyBgmState();
            OnSoundToggled?.Invoke(_soundEnabled);
        }

        public void ToggleSound()
        {
            SetSoundEnabled(!_soundEnabled);
        }

        public void OnGameStateChanged(GameState state)
        {
            if (!_soundEnabled)
                return;

            if (state == GameState.Playing)
                PlayBgm();
            else
                StopBgm();
        }

        /// <summary>Correct tap — pop + random pitch micro-variation</summary>
        public void PlayCorrectSound()
        {
            PlaySfxWithRandomPitch(correctClip, correctVolume);
        }

        /// <summary>Full color cycle (Perfect!) — coin collect</summary>
        public void PlayCoinSound()
        {
            PlaySfxWithRandomPitch(coinClip, coinVolume);
        }

        /// <summary>Wrong color — game over sting</summary>
        public void PlayWrongSound()
        {
            if (!_soundEnabled || wrongClip == null)
                return;

            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(wrongClip, wrongVolume);
        }

        /// <summary>Wrong color tap — combo break, game continues</summary>
        public void PlayMissSound()
        {
            if (!_soundEnabled || correctClip == null)
                return;

            _sfxSource.pitch = 0.82f;
            _sfxSource.PlayOneShot(correctClip, correctVolume * 0.55f);
            _sfxSource.pitch = 1f;
        }

        private void PlaySfxWithRandomPitch(AudioClip clip, float volume)
        {
            if (!_soundEnabled || clip == null)
                return;

            _sfxSource.pitch = Random.Range(pitchMin, pitchMax);
            _sfxSource.PlayOneShot(clip, volume);
            _sfxSource.pitch = 1f;
        }

        private void PlayBgm()
        {
            if (bgmClip == null || _bgmSource.isPlaying)
                return;

            _bgmSource.clip = bgmClip;
            _bgmSource.volume = bgmVolume;
            _bgmSource.pitch = 1f;
            _bgmSource.Play();
        }

        private void StopBgm()
        {
            if (_bgmSource.isPlaying)
                _bgmSource.Stop();
        }

        private void ApplyBgmState()
        {
            if (_soundEnabled)
            {
                if (GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
                    PlayBgm();
            }
            else
            {
                StopBgm();
            }
        }
    }
}
