using System;
using System.Collections.Generic;
using UnityEngine;

namespace SuikaMerge.Core
{
    [Serializable]
    public struct RunSummary
    {
        public int finalScore;
        public int bestScore;
        public bool isNewHighScore;
        public int highestTierIndex;
        public int totalMerges;
        public string themeId;
        public string themeDisplayName;
    }

    public class ThemeManager : MonoBehaviour
    {
        private const string RegistryResourcePath = "ThemeRegistry";
        private const string SelectedThemePrefKey = "Suika_SelectedThemeId";
        private const string HighScorePrefix = "Suika_HighScore_";

        private static ThemeManager _instance;
        public static ThemeManager Instance
        {
            get
            {
                if (_instance == null)
                {
#if UNITY_2023_1_OR_NEWER
                    _instance = FindFirstObjectByType<ThemeManager>();
#else
                    _instance = FindObjectOfType<ThemeManager>();
#endif
                    if (_instance == null)
                    {
                        var go = new GameObject("ThemeManager");
                        _instance = go.AddComponent<ThemeManager>();
                    }
                }
                return _instance;
            }
        }

        [SerializeField] private ThemeRegistrySO registry;

        public GameThemeSO ActiveTheme { get; private set; }
        public RunSummary LastRunSummary { get; set; }

        public IReadOnlyList<GameThemeSO> AllThemes
        {
            get
            {
                EnsureLoaded();
                return registry != null ? registry.themes : (IReadOnlyList<GameThemeSO>)Array.Empty<GameThemeSO>();
            }
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureLoaded();
        }

        public void EnsureLoaded()
        {
            if (registry == null)
            {
                registry = Resources.Load<ThemeRegistrySO>(RegistryResourcePath);
            }

            if (ActiveTheme == null && registry != null && registry.themes.Count > 0)
            {
                string savedId = PlayerPrefs.GetString(SelectedThemePrefKey, "fruits");
                GameThemeSO matched = null;
                foreach (var t in registry.themes)
                {
                    if (t != null && t.themeId == savedId && t.isImplemented)
                    {
                        matched = t;
                        break;
                    }
                }
                if (matched == null)
                {
                    foreach (var t in registry.themes)
                    {
                        if (t != null && t.isImplemented)
                        {
                            matched = t;
                            break;
                        }
                    }
                }
                ActiveTheme = matched != null ? matched : registry.themes[0];
            }
        }

        public bool SelectTheme(int index)
        {
            EnsureLoaded();
            if (registry == null || index < 0 || index >= registry.themes.Count) return false;
            var candidate = registry.themes[index];
            if (candidate == null || !candidate.isImplemented) return false;

            ActiveTheme = candidate;
            PlayerPrefs.SetString(SelectedThemePrefKey, candidate.themeId);
            PlayerPrefs.Save();
            return true;
        }

        public bool SelectThemeById(string themeId)
        {
            EnsureLoaded();
            if (registry == null) return false;
            for (int i = 0; i < registry.themes.Count; i++)
            {
                if (registry.themes[i] != null && registry.themes[i].themeId == themeId)
                {
                    return SelectTheme(i);
                }
            }
            return false;
        }

        public int GetHighScore(string themeId = null)
        {
            string id = string.IsNullOrEmpty(themeId) ? (ActiveTheme != null ? ActiveTheme.themeId : "fruits") : themeId;
            return PlayerPrefs.GetInt(HighScorePrefix + id, 0);
        }

        public bool SetHighScoreIfHigher(int score, string themeId = null)
        {
            string id = string.IsNullOrEmpty(themeId) ? (ActiveTheme != null ? ActiveTheme.themeId : "fruits") : themeId;
            int currentBest = GetHighScore(id);
            if (score > currentBest)
            {
                PlayerPrefs.SetInt(HighScorePrefix + id, score);
                PlayerPrefs.Save();
                return true;
            }
            return false;
        }

        public void ResetAllHighScores()
        {
            EnsureLoaded();
            if (registry != null)
            {
                foreach (var t in registry.themes)
                {
                    if (t != null)
                    {
                        PlayerPrefs.DeleteKey(HighScorePrefix + t.themeId);
                    }
                }
            }
            PlayerPrefs.DeleteKey(HighScorePrefix + "fruits");
            PlayerPrefs.Save();
        }
    }
}
