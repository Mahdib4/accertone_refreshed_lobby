using UnityEngine;

namespace AccertOne.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource uiSfxSource;

        [Header("Clips")]
        [SerializeField] private AudioClip garageAmbienceLoop;
        [SerializeField] private AudioClip hoverClip;
        [SerializeField] private AudioClip selectClip;
        [SerializeField] private AudioClip tabSwitchClip;
        [SerializeField] private AudioClip backClip;
        [SerializeField] private AudioClip confirmClip;
        [SerializeField] private AudioClip errorClip;

        private float _masterVolume = 0.85f;
        private float _engineVolume = 0.80f;
        private float _effectsVolume = 0.75f;
        private float _musicVolume = 0.65f;
        private float _uiVolume = 0.80f;

        private float _lastHoverTime;

        public bool IsAmbiencePlaying => ambienceSource != null && ambienceSource.isPlaying;
        public float MasterVolume => _masterVolume;
        public float EngineVolume => _engineVolume;
        public float EffectsVolume => _effectsVolume;
        public float MusicVolume => _musicVolume;
        public float UiVolume => _uiVolume;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            EnsureSources();
            ApplyVolumes();
        }

        private void Start()
        {
            StartAmbience();
        }

        public void ConfigureClips(
            AudioClip ambience,
            AudioClip hover,
            AudioClip select,
            AudioClip tabSwitch,
            AudioClip back,
            AudioClip confirm,
            AudioClip error)
        {
            garageAmbienceLoop = ambience;
            hoverClip = hover;
            selectClip = select;
            tabSwitchClip = tabSwitch;
            backClip = back;
            confirmClip = confirm;
            errorClip = error;
            EnsureSources();
            StartAmbience();
        }

        public void SetVolumes(float master, float engine, float effects, float music, float ui)
        {
            _masterVolume = Mathf.Clamp01(master);
            _engineVolume = Mathf.Clamp01(engine);
            _effectsVolume = Mathf.Clamp01(effects);
            _musicVolume = Mathf.Clamp01(music);
            _uiVolume = Mathf.Clamp01(ui);
            ApplyVolumes();
        }

        public void StartAmbience()
        {
            EnsureSources();
            if (garageAmbienceLoop != null && !ambienceSource.isPlaying)
            {
                ambienceSource.clip = garageAmbienceLoop;
                ambienceSource.loop = true;
                ambienceSource.Play();
            }
        }

        public void PlayHover()
        {
            if (Time.unscaledTime - _lastHoverTime < 0.045f)
            {
                return;
            }

            _lastHoverTime = Time.unscaledTime;
            PlayUiOneShot(hoverClip, 0.42f);
        }

        public void PlaySelect() => PlayUiOneShot(selectClip, 0.68f);
        public void PlayTabSwitch() => PlayUiOneShot(tabSwitchClip, 0.62f);
        public void PlayBack() => PlayUiOneShot(backClip, 0.64f);
        public void PlayConfirm() => PlayUiOneShot(confirmClip, 0.72f);
        public void PlayError() => PlayUiOneShot(errorClip, 0.70f);

        private void PlayUiOneShot(AudioClip clip, float baseGain)
        {
            if (clip == null)
            {
                return;
            }

            EnsureSources();
            float effective = _masterVolume * _uiVolume * baseGain;
            if (effective > 0.001f)
            {
                uiSfxSource.PlayOneShot(clip, effective);
            }
        }

        private void ApplyVolumes()
        {
            AudioListener.volume = _masterVolume;
            if (ambienceSource != null)
            {
                ambienceSource.volume = 0.28f * _effectsVolume;
            }
            if (uiSfxSource != null)
            {
                uiSfxSource.volume = 1f;
            }
        }

        private void EnsureSources()
        {
            if (ambienceSource == null)
            {
                ambienceSource = gameObject.AddComponent<AudioSource>();
                ambienceSource.playOnAwake = false;
                ambienceSource.loop = true;
                ambienceSource.spatialBlend = 0f;
            }

            if (uiSfxSource == null)
            {
                uiSfxSource = gameObject.AddComponent<AudioSource>();
                uiSfxSource.playOnAwake = false;
                uiSfxSource.loop = false;
                uiSfxSource.spatialBlend = 0f;
            }
        }
    }
}
