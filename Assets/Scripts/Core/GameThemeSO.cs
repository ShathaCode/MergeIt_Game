using System;
using UnityEngine;

namespace SuikaMerge.Core
{
    [Serializable]
    public class MergeItemTier
    {
        public string itemName = "Cherry";
        public int tierIndex = 0;
        public Sprite sprite;
        public float scale = 0.133f;
        public float colliderRadius = 1.92f;
        public Vector2 colliderOffset = Vector2.zero;
        public float mass = 2.20f;
        public int pointsOnMerge = 1;
        public Color mergeParticleColor = new Color(1f, 0.35f, 0.45f, 1f);

        [Header("Optional Prefabs")]
        public GameObject optionalPhysicsPrefab;
        public GameObject optionalPreviewPrefab;

        public float WorldRadius => Mathf.Max(0.05f, colliderRadius * scale);
    }

    [CreateAssetMenu(fileName = "Theme_New", menuName = "Merge It/Game Theme")]
    public class GameThemeSO : ScriptableObject
    {
        [Header("Theme Identity")]
        public string themeId = "fruits";
        public string displayName = "Fruits";
        [TextArea(2, 3)]
        public string subtitle = "Classic Watermelon Merge";
        public bool isImplemented = true;
        public Sprite cardPreviewSprite;

        [Header("Visuals")]
        public Sprite backgroundSprite;
        public Sprite dropperSprite;
        public Sprite bubbleSprite;
        public Sprite evolutionWheelSprite;   
        public Sprite cycleArrowSprite;
        public Sprite particleSprite;
        public Color boxFrameColor = new Color(0.98f, 0.957f, 0.616f, 1f);
        public Color boxFillColor = new Color(0.969f, 0.706f, 0.678f, 0.37f);
        public Color dangerLineColor = new Color(1f, 0.25f, 0.28f, 0.9f);
        public Color aimLineColor = new Color(1f, 1f, 1f, 0.88f);
        public Color scoreTextColor = new Color(1f, 0.91f, 0.42f, 1f);
        public Color scoreOutlineColor = new Color(0.42f, 0.34f, 0.08f, 1f);

        [Header("Audio")]
        public AudioClip backgroundMusic;
        public AudioClip dropSfx;
        public AudioClip mergeSfx;
        public AudioClip maxTierSfx;
        public AudioClip gameOverSfx;
        public AudioClip buttonClickSfx;

        [Header("Challenge: Solar Wind (optional)")]
        [Tooltip("Every few seconds a warned gust pushes the items left or right inside the box.")]
        public bool solarWindEnabled = false;
        public float solarWindFirstDelay = 15f;
        public float solarWindIntervalMax = 22f;      // seconds between gusts at the start
        public float solarWindIntervalMin = 10f;      // seconds between gusts at full difficulty
        public float solarWindWarningTime = 1.5f;     // warning shown before the gust
        public float solarWindDuration = 2.5f;
        public float solarWindStrength = 3f;          // push (units/s^2) at the start
        public float solarWindMaxStrength = 5.5f;     // push at full difficulty
        public int solarWindFullDifficultyScore = 1500;

        [Header("Evolution Tiers")]
        public int highestStartingIndex = 4;
        public MergeItemTier[] tiers = Array.Empty<MergeItemTier>();

        public int TierCount => tiers != null ? tiers.Length : 0;

        public MergeItemTier GetTier(int index)
        {
            if (tiers == null || tiers.Length == 0) return null;
            int clamped = Mathf.Clamp(index, 0, tiers.Length - 1);
            return tiers[clamped];
        }
    }
}
