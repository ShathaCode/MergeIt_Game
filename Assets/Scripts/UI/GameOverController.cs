using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SuikaMerge.Core;

namespace SuikaMerge.UI
{
    public class GameOverController : MonoBehaviour
    {
        [SerializeField] private Text finalScoreText;
        [SerializeField] private Text bestScoreText;
        [SerializeField] private Text newBestBadgeText;
        [SerializeField] private Text statsText;
        [SerializeField] private Image highestTierImage;
        [SerializeField] private Text highestTierNameText;

        private void Start()
        {
            Time.timeScale = 1f;
            ThemeManager.Instance.EnsureLoaded();
            var summary = ThemeManager.Instance.LastRunSummary;
            var theme = ThemeManager.Instance.ActiveTheme;

            if (string.IsNullOrEmpty(summary.themeDisplayName) && theme != null)
            {
                summary.themeDisplayName = theme.displayName;
                summary.bestScore = ThemeManager.Instance.GetHighScore(theme.themeId);
            }

            if (finalScoreText != null) finalScoreText.text = summary.finalScore.ToString();
            if (bestScoreText != null) bestScoreText.text = $"BEST SCORE: {summary.bestScore}";
            if (newBestBadgeText != null) newBestBadgeText.gameObject.SetActive(summary.isNewHighScore && summary.finalScore > 0);
            if (statsText != null) statsText.text = $"THEME: {summary.themeDisplayName?.ToUpperInvariant()}   |   MERGES: {summary.totalMerges}";

            var tier = theme != null ? theme.GetTier(summary.highestTierIndex) : null;
            if (tier != null)
            {
                if (highestTierImage != null)
                {
                    highestTierImage.sprite = tier.sprite;
                    highestTierImage.preserveAspect = true;
                    highestTierImage.enabled = tier.sprite != null;
                }
                if (highestTierNameText != null) highestTierNameText.text = $"HIGHEST: {tier.itemName.ToUpperInvariant()}";
            }
        }

        public void OnPlayAgainPressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("04_Gameplay");
        }

        public void OnChangeThemePressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("02_ThemeSelect");
        }

        public void OnMainMenuPressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("01_MainMenu");
        }
    }
}
