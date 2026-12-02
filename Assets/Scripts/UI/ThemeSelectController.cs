using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SuikaMerge.Core;

namespace SuikaMerge.UI
{
    public class ThemeSelectController : MonoBehaviour
    {
        [System.Serializable]
        public class ThemeCardSlot
        {
            public Image cardBackground;
            public Image previewImage;
            public Text titleText;
            public Text subtitleText;
            public Text statusBadgeText;
            public Text highScoreText;
            public Button actionButton;
            public Text actionButtonText;
        }

        [SerializeField] private List<ThemeCardSlot> cardSlots = new List<ThemeCardSlot>();

        private void Start()
        {
            Time.timeScale = 1f;
            ThemeManager.Instance.EnsureLoaded();
            RefreshCards();
        }

        public void RefreshCards()
        {
            var themes = ThemeManager.Instance.AllThemes;
            var active = ThemeManager.Instance.ActiveTheme;

            for (int i = 0; i < cardSlots.Count; i++)
            {
                var slot = cardSlots[i];
                if (slot == null) continue;

                if (i >= themes.Count || themes[i] == null)
                {
                    if (slot.titleText != null) slot.titleText.text = $"Theme {i + 1}";
                    if (slot.subtitleText != null) slot.subtitleText.text = "";
                    if (slot.statusBadgeText != null) slot.statusBadgeText.text = "SOON";
                    if (slot.highScoreText != null) slot.highScoreText.text = "";
                    if (slot.actionButton != null) slot.actionButton.interactable = false;
                    if (slot.actionButtonText != null) slot.actionButtonText.text = "SOON";
                    continue;
                }

                var theme = themes[i];
                int capturedIndex = i;
                bool isSelected = active != null && active.themeId == theme.themeId;

                if (slot.previewImage != null && theme.cardPreviewSprite != null)
                {
                    slot.previewImage.sprite = theme.cardPreviewSprite;
                    slot.previewImage.preserveAspect = true;
                }

                if (slot.titleText != null) slot.titleText.text = theme.displayName;

                if (theme.isImplemented)
                {
                    if (slot.subtitleText != null) slot.subtitleText.text = theme.subtitle;
                    if (slot.highScoreText != null) slot.highScoreText.text = $"BEST: {ThemeManager.Instance.GetHighScore(theme.themeId)}";
                    if (slot.statusBadgeText != null)
                    {
                        slot.statusBadgeText.text = isSelected ? "ACTIVE" : "READY";
                        slot.statusBadgeText.color = isSelected ? new Color(0.12f, 0.56f, 0.24f) : new Color(0.20f, 0.45f, 0.72f);
                    }
                    if (slot.cardBackground != null)
                    {
                        slot.cardBackground.color = isSelected ? new Color(1f, 0.98f, 0.86f, 1f) : new Color(1f, 1f, 1f, 0.96f);
                    }
                    if (slot.actionButton != null)
                    {
                        slot.actionButton.onClick.RemoveAllListeners();
                        slot.actionButton.interactable = true;
                        var btnImg = slot.actionButton.GetComponent<Image>();
                        if (btnImg != null) btnImg.color = new Color(0.48f, 0.84f, 0.44f, 1f);
                        slot.actionButton.onClick.AddListener(() => OnCardActionClicked(capturedIndex));
                    }
                    if (slot.actionButtonText != null)
                    {
                        slot.actionButtonText.text = isSelected ? "PLAY NOW" : "SELECT & PLAY";
                    }
                }
                else
                {
                    if (slot.subtitleText != null) slot.subtitleText.text = "";
                    if (slot.highScoreText != null) slot.highScoreText.text = "";
                    if (slot.statusBadgeText != null)
                    {
                        slot.statusBadgeText.text = "SOON";
                        slot.statusBadgeText.color = new Color(0.55f, 0.42f, 0.24f);
                    }
                    if (slot.cardBackground != null)
                    {
                        slot.cardBackground.color = new Color(0.92f, 0.92f, 0.94f, 0.90f);
                    }
                    if (slot.actionButton != null)
                    {
                        slot.actionButton.onClick.RemoveAllListeners();
                        slot.actionButton.interactable = false;
                        var btnImg = slot.actionButton.GetComponent<Image>();
                        if (btnImg != null) btnImg.color = new Color(0.75f, 0.75f, 0.78f, 1f);
                    }
                    if (slot.actionButtonText != null)
                    {
                        slot.actionButtonText.text = "SOON";
                    }
                }
            }
        }

        private void OnCardActionClicked(int index)
        {
            AudioManager.Instance.PlayClick();
            var themes = ThemeManager.Instance.AllThemes;
            if (index < 0 || index >= themes.Count || themes[index] == null) return;

            var theme = themes[index];
            if (theme.isImplemented)
            {
                ThemeManager.Instance.SelectTheme(index);
                SceneManager.LoadScene("04_Gameplay");
            }
        }

        public void OnBackPressed()
        {
            AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("01_MainMenu");
        }
    }
}
