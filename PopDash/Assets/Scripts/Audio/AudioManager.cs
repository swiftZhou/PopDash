using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// SFX, BGM, and mute toggle (persisted via PlayerPrefs)
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public const string SoundEnabledKey = "PopDash_SoundEnabled";

        public static AudioManager Instance { get; private set; }

        [Header("Optional clips (Pixabay MP3)")]
        [SerializeField] private AudioClip correctClip;
        [SerializeField] private AudioClip wrongClip;
        [SerializeField] private AudioClip bgmClip;

        [Header("Volume")]
        [Range(0f, 1f)]
        [SerializeField] private float correctVolume = 0.8f;
        [Range(0f, 1f)]
        [SerializeField] private float wrongVolume = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float bgmVolume = 0.18f;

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

            if (correctClip == null)
                correctClip = ProceduralSfx.CreatePop();
            if (wrongClip == null)
                wrongClip = ProceduralSfx.CreateBuzz();
            if (bgmClip == null)
                bgmClip = ProceduralSfx.CreateAmbientLoop();

            _soundEnabled = PlayerPrefs.GetInt(SoundEnabledKey, 1) == 1;
        }

        private void Start()
        {
            ApplyBgmState();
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

        public void PlayCorrectSound(int pitchStep = 0)
        {
            if (!_soundEnabled || correctClip == null)
                return;

            float pitch = 1f + pitchStep * 0.08f;
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(correctClip, correctVolume);
            _sfxSource.pitch = 1f;
        }

        public void PlayWrongSound()
        {
            if (!_soundEnabled || wrongClip == null)
                return;

            _sfxSource.PlayOneShot(wrongClip, wrongVolume);
        }

        private void PlayBgm()
        {
            if (bgmClip == null || _bgmSource.isPlaying)
                return;

            _bgmSource.clip = bgmClip;
            _bgmSource.volume = bgmVolume;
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
