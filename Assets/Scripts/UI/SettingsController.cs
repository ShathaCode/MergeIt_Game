using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SuikaMerge.Core;

namespace SuikaMerge.UI
{
    public class SettingsController : MonoBehaviour
    {
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Text musicValueText;
        [SerializeField] private Text sfxValueText;
        [SerializeField] private Toggle muteToggle;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Text controlModeText;
        [SerializeField] private Text statusFeedbackText;

        private void Start()
        {
            Time.timeScale = 1f;

            if (musicSlider != null)
            {
                musicSlider.value = GameSettings.MusicVolume;
                musicSlider.onValueChanged.AddListener(OnMusicChanged);
            }
            if (sfxSlider != null)
            {
                sfxSlider.value = GameSettings.SfxVolume;
                sfxSlider.onValueChanged.AddListener(OnSfxChanged);
            }
            if (muteToggle != null)
            {
                muteToggle.isOn = GameSettings.IsMuted;
                muteToggle.onValueChanged.AddListener(OnMuteChanged);
            }
            if (fullscreenToggle != null)
            {
                fullscreenToggle.isOn = GameSettings.IsFullscreen;
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            }

            RefreshLabels();
        }

        private void OnMusicChanged(float v)
        {
            GameSettings.MusicVolume = v;
            AudioManager.Instance.ApplySettings();
            RefreshLabels();
        }

        private void OnSfxChanged(float v)
        {
            GameSettings.SfxVolume = v;
            AudioManager.Instance.ApplySettings();
            RefreshLabels();
        }

        private void OnMuteChanged(bool muted)
        {
            GameSettings.IsMuted = muted;
            AudioManager.Instance.ApplySettings();
            AudioManager.Instance.PlayClick();
        }

        private void OnFullscreenChanged(bool fs)
        {
            GameSettings.IsFullscreen = fs;
            AudioManager.Instance.PlayClick();
        }

        public void OnCycleControlMode()
        {
            AudioManager.Instance.PlayClick();
            int next = ((int)GameSettings.CurrentControlMode + 1) % 3;
            GameSettings.CurrentControlMode = (ControlMode)next;
            RefreshLabels();
        }

        public void OnResetHighScores()
        {
            AudioManager.Instance.PlayClick();
            ThemeManager.Instance.ResetAllHighScores();
            if (statusFeedbackText != null)
            {
                statusFeedbackText.text = "All theme high scores reset to 0.";
            }
        }

        public void OnBackPressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("01_MainMenu");
        }

        private void RefreshLabels()
        {
            if (musicValueText != null) musicValueText.text = $"{Mathf.RoundToInt(GameSettings.MusicVolume * 100f)}%";
            if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(GameSettings.SfxVolume * 100f)}%";
            if (controlModeText != null)
            {
                controlModeText.text = GameSettings.CurrentControlMode switch
                {
                    ControlMode.MouseOnly => "MOUSE ONLY",
                    ControlMode.KeyboardOnly => "KEYBOARD ONLY (A/D + SPACE)",
                    _ => "MOUSE + KEYBOARD"
                };
            }
        }
    }
}
