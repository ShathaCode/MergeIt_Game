using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SuikaMerge.Core;

namespace SuikaMerge.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Text activeThemeBadgeText;
        [SerializeField] private Text highScoreBadgeText;

        private void Start()
        {
            Time.timeScale = 1f;
            ThemeManager.Instance.EnsureLoaded();
            var theme = ThemeManager.Instance.ActiveTheme;

            if (theme != null)
            {
                if (activeThemeBadgeText != null)
                    activeThemeBadgeText.text = $"ACTIVE THEME: {theme.displayName.ToUpperInvariant()}";
                if (highScoreBadgeText != null)
                    highScoreBadgeText.text = $"HIGH SCORE: {ThemeManager.Instance.GetHighScore(theme.themeId)}";
                if (theme.backgroundMusic != null)
                    AudioManager.Instance.PlayMusic(theme.backgroundMusic);
            }
        }

        public void OnPlayPressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("04_Gameplay");
        }

        public void OnSelectThemePressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("02_ThemeSelect");
        }

        public void OnSettingsPressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("03_Settings");
        }

        public void OnQuitPressed()
        {
            AudioManager.Instance.PlayClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
