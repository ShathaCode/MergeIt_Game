using UnityEngine;

namespace SuikaMerge.Core
{
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
#if UNITY_2023_1_OR_NEWER
                    _instance = FindFirstObjectByType<AudioManager>();
#else
                    _instance = FindObjectOfType<AudioManager>();
#endif
                    if (_instance == null)
                    {
                        var go = new GameObject("AudioManager");
                        _instance = go.AddComponent<AudioManager>();
                    }
                }
                return _instance;
            }
        }

        private AudioSource _musicSource;
        private AudioSource _sfxSource;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;

            ApplySettings();
        }

        public void ApplySettings()
        {
            bool muted = GameSettings.IsMuted;
            if (_musicSource != null)
            {
                _musicSource.mute = muted;
                _musicSource.volume = GameSettings.MusicVolume;
            }
            if (_sfxSource != null)
            {
                _sfxSource.mute = muted;
                _sfxSource.volume = GameSettings.SfxVolume;
            }
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || _musicSource == null) return;
            ApplySettings();
            if (_musicSource.clip == clip && _musicSource.isPlaying) return;
            _musicSource.clip = clip;
            _musicSource.Play();
        }

        public void StopMusic()
        {
            if (_musicSource != null && _musicSource.isPlaying)
            {
                _musicSource.Stop();
            }
        }

        public void PlaySfx(AudioClip clip, float pitch = 1f, float volumeScale = 1f)
        {
            if (clip == null || _sfxSource == null || GameSettings.IsMuted) return;
            _sfxSource.pitch = Mathf.Clamp(pitch, 0.5f, 2.0f);
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(GameSettings.SfxVolume * volumeScale));
        }

        public void PlayClick()
        {
            var theme = ThemeManager.Instance.ActiveTheme;
            if (theme != null && theme.buttonClickSfx != null)
            {
                PlaySfx(theme.buttonClickSfx, 1f, 0.85f);
            }
        }
    }
}
