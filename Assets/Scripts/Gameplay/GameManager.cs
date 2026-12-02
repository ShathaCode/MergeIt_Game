using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SuikaMerge.Core;
using SuikaMerge.UI;

namespace SuikaMerge.Gameplay
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Core Gameplay Settings")]
        public float timeTillGameOver = 1.5f;
        public float fadeTime = 0.65f;

        [Header("HUD & Panels")]
        [SerializeField] private Image evolutionWheelBubble;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text highScoreText;
        [SerializeField] private Image gameOverFadePanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Text muteButtonText;
        [SerializeField] private RadialLayoutGroup evolutionWheel;
        [SerializeField] private Image[] themeBubbles;
        [SerializeField] private Image cycleArrowImage;

        [Header("World Visuals")]
        [SerializeField] private SpriteRenderer backgroundRenderer;
        [SerializeField] private SpriteRenderer boxOutlineRenderer;
        [SerializeField] private SpriteRenderer boxFillRenderer;
        [SerializeField] private SpriteRenderer dropperSpriteRenderer;
        [SerializeField] private SpriteRenderer dangerLineRenderer;
        [SerializeField] private AimLineController aimLineController;

        public int CurrentScore { get; private set; }
        public int HighScore { get; private set; }
        public int TotalMerges { get; private set; }
        public int HighestTierReached { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsPaused { get; private set; }

        private float _dangerProgress = 0f;
        private Color _baseDangerColor = new Color(1f, 0.25f, 0.28f, 0.9f);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Time.timeScale = 1f;
        }

        private void Start()
        {
            CurrentScore = 0;
            TotalMerges = 0;
            HighestTierReached = 0;
            IsGameOver = false;
            IsPaused = false;

            if (pausePanel != null) pausePanel.SetActive(false);

            ApplyActiveTheme();
            RefreshScoreUI();
            RefreshMuteUI();

            if (gameOverFadePanel != null)
            {
                StartCoroutine(FadePanelRoutine(1f, 0f, fadeTime * 0.7f, deactivateAtEnd: true));
            }
        }

        private void Update()
        {
            if (!IsGameOver && Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }

            if (dangerLineRenderer != null)
            {
                Color c = _baseDangerColor;
                if (_dangerProgress > 0.02f)
                {
                    float pulse = 0.55f + 0.45f * Mathf.Sin(Time.time * 12f);
                    c.a = Mathf.Clamp01(0.35f + _dangerProgress * 0.65f * pulse);
                }
                else
                {
                    c.a = 0f;
                }
                dangerLineRenderer.color = c;
                _dangerProgress = Mathf.Max(0f, _dangerProgress - Time.deltaTime * 2.5f);
            }
        }

        public void ApplyActiveTheme()
        {
            var theme = ThemeManager.Instance.ActiveTheme;
            if (theme == null) return;

            HighScore = ThemeManager.Instance.GetHighScore(theme.themeId);

            if (backgroundRenderer != null && theme.backgroundSprite != null)
                backgroundRenderer.sprite = theme.backgroundSprite;
            if (boxOutlineRenderer != null)
                boxOutlineRenderer.color = theme.boxFrameColor;
            if (boxFillRenderer != null)
                boxFillRenderer.color = theme.boxFillColor;
            if (dropperSpriteRenderer != null && theme.dropperSprite != null)
                dropperSpriteRenderer.sprite = theme.dropperSprite;
            if (aimLineController != null)
                aimLineController.SetLineColor(theme.aimLineColor);

            _baseDangerColor = theme.dangerLineColor;

            if (themeBubbles != null && theme.bubbleSprite != null)
            {
                foreach (var bub in themeBubbles)
                {
                    if (bub != null) bub.sprite = theme.bubbleSprite;
                }
                if (evolutionWheelBubble != null && theme.evolutionWheelSprite != null)
                    evolutionWheelBubble.sprite = theme.evolutionWheelSprite;
            }

            if (cycleArrowImage != null && theme.cycleArrowSprite != null)
                cycleArrowImage.sprite = theme.cycleArrowSprite;

            if (scoreText != null)
            {
                scoreText.color = theme.scoreTextColor;
                var outline = scoreText.GetComponent<Outline>();
                if (outline != null) outline.effectColor = theme.scoreOutlineColor;
            }

            if (MergeJuiceFX.Instance != null && theme.particleSprite != null)
            {
                MergeJuiceFX.Instance.SetParticleSprite(theme.particleSprite);
            }

            PopulateEvolutionWheel(theme);

            if (theme.backgroundMusic != null)
            {
                AudioManager.Instance.PlayMusic(theme.backgroundMusic);
            }
        }

        private void PopulateEvolutionWheel(GameThemeSO theme)
        {
            if (evolutionWheel == null || theme == null || theme.tiers == null) return;

            for (int i = evolutionWheel.transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(evolutionWheel.transform.GetChild(i).gameObject);
            }

            for (int i = 0; i < theme.tiers.Length; i++)
            {
                var tier = theme.tiers[i];
                if (tier == null) continue;
                var iconGo = new GameObject($"TierIcon_{i + 1:00}_{tier.itemName}");
                iconGo.transform.SetParent(evolutionWheel.transform, false);
                var rt = iconGo.AddComponent<RectTransform>();
                float size = Mathf.Lerp(30f, 50f, i / Mathf.Max(1f, theme.tiers.Length - 1f));
                rt.sizeDelta = new Vector2(size, size);
                var img = iconGo.AddComponent<Image>();
                img.sprite = tier.sprite;
                img.preserveAspect = true;
                img.raycastTarget = false;
            }

            evolutionWheel.CalculateRadial();
        }

        public void IncreaseScore(int amount, int mergedFromTierIndex = 0, Vector3? worldPos = null)
        {
            if (IsGameOver) return;
            CurrentScore += Mathf.Max(0, amount);
            TotalMerges++;
            int createdTier = Mathf.Min(mergedFromTierIndex + 1, (ThemeManager.Instance.ActiveTheme?.TierCount ?? 11) - 1);
            if (createdTier > HighestTierReached) HighestTierReached = createdTier;

            if (CurrentScore > HighScore)
            {
                HighScore = CurrentScore;
            }

            RefreshScoreUI();

            if (worldPos.HasValue && MergeJuiceFX.Instance != null)
            {
                MergeJuiceFX.Instance.SpawnScorePopup(worldPos.Value, amount);
            }
        }

        public void ReportDangerProgress(float normalizedRatio)
        {
            _dangerProgress = Mathf.Max(_dangerProgress, Mathf.Clamp01(normalizedRatio));
        }

        public void GameOver()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            IsPaused = false;
            Time.timeScale = 1f;

            var theme = ThemeManager.Instance.ActiveTheme;
            string themeId = theme != null ? theme.themeId : "fruits";
            string themeName = theme != null ? theme.displayName : "Fruits";
            bool isNewBest = ThemeManager.Instance.SetHighScoreIfHigher(CurrentScore, themeId);
            int best = ThemeManager.Instance.GetHighScore(themeId);

            ThemeManager.Instance.LastRunSummary = new RunSummary
            {
                finalScore = CurrentScore,
                bestScore = best,
                isNewHighScore = isNewBest,
                highestTierIndex = HighestTierReached,
                totalMerges = TotalMerges,
                themeId = themeId,
                themeDisplayName = themeName
            };

            if (theme != null && theme.gameOverSfx != null)
            {
                AudioManager.Instance.PlaySfx(theme.gameOverSfx, 1f, 0.9f);
            }

            StartCoroutine(GameOverSequence());
        }

        private IEnumerator GameOverSequence()
        {
            if (gameOverFadePanel != null)
            {
                yield return StartCoroutine(FadePanelRoutine(0f, 1f, fadeTime, deactivateAtEnd: false));
            }
            else
            {
                yield return new WaitForSeconds(0.4f);
            }

            SceneManager.LoadScene("05_GameOver");
        }

        private IEnumerator FadePanelRoutine(float fromAlpha, float toAlpha, float duration, bool deactivateAtEnd)
        {
            if (gameOverFadePanel == null) yield break;
            gameOverFadePanel.gameObject.SetActive(true);
            Color c = gameOverFadePanel.color;
            c.a = fromAlpha;
            gameOverFadePanel.color = c;

            float elapsed = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                c.a = Mathf.Lerp(fromAlpha, toAlpha, Mathf.Clamp01(elapsed / dur));
                gameOverFadePanel.color = c;
                yield return null;
            }
            c.a = toAlpha;
            gameOverFadePanel.color = c;

            if (deactivateAtEnd)
            {
                gameOverFadePanel.gameObject.SetActive(false);
            }
        }

        public void TogglePause()
        {
            if (IsGameOver) return;
            AudioManager.Instance.PlayClick();
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            if (pausePanel != null) pausePanel.SetActive(IsPaused);
        }

        public void ResumeGame()
        {
            AudioManager.Instance.PlayClick();
            IsPaused = false;
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void RestartGame()
        {
            AudioManager.Instance.PlayClick();
            Time.timeScale = 1f;
            SceneManager.LoadScene("04_Gameplay");
        }

        public void OpenSettings()
        {
            AudioManager.Instance.PlayClick();
            Time.timeScale = 1f;
            SceneManager.LoadScene("03_Settings");
        }

        public void ReturnToMainMenu()
        {
            AudioManager.Instance.PlayClick();
            Time.timeScale = 1f;
            SceneManager.LoadScene("01_MainMenu");
        }

        public void ToggleMute()
        {
            GameSettings.IsMuted = !GameSettings.IsMuted;
            AudioManager.Instance.ApplySettings();
            AudioManager.Instance.PlayClick();
            RefreshMuteUI();
        }

        private void RefreshScoreUI()
        {
            if (scoreText != null) scoreText.text = CurrentScore.ToString();
            if (highScoreText != null) highScoreText.text = $"BEST {HighScore}";
        }

        private void RefreshMuteUI()
        {
            if (muteButtonText != null)
            {
                muteButtonText.text = GameSettings.IsMuted ? "SFX: OFF" : "SFX: ON";
            }
        }
    }
}
