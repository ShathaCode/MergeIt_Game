using System.Threading;
using UnityEngine;
using SuikaMerge.Core;

namespace SuikaMerge.Gameplay
{
    public class FruitCombiner : MonoBehaviour
    {
        private static long _nextUid = 0;

        private FruitInfo _info;
        private long _uid;
        public bool hasCombined { get; private set; } = false;

        private void Awake()
        {
            _info = GetComponent<FruitInfo>();
            _uid = Interlocked.Increment(ref _nextUid);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (hasCombined || _info == null) return;
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

            var otherObj = collision.gameObject;
            if (!otherObj.TryGetComponent<FruitInfo>(out var otherInfo)) return;
            if (!otherObj.TryGetComponent<FruitCombiner>(out var otherCombiner)) return;

            if (otherCombiner.hasCombined) return;
            if (_info.fruitIndex != otherInfo.fruitIndex) return;

            // Only let the higher unique ID run to prevent double-spawning on simultaneous contacts
            if (_uid < otherCombiner._uid) return;

            hasCombined = true;
            otherCombiner.hasCombined = true;

            Vector3 middlePos = (transform.position + otherObj.transform.position) * 0.5f;
            var theme = ThemeManager.Instance.ActiveTheme;
            int maxIndex = theme != null && theme.TierCount > 0 ? theme.TierCount - 1 : 10;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.IncreaseScore(_info.pointsWhenAnnihilated, _info.fruitIndex, middlePos);
            }

            if (_info.fruitIndex >= maxIndex)
            {
                // Max tier (Watermelon + Watermelon): mutual annihilation!
                if (MergeJuiceFX.Instance != null)
                {
                    MergeJuiceFX.Instance.SpawnBurst(middlePos, _info.mergeParticleColor, 26, 2.2f);
                }
                if (theme != null && theme.maxTierSfx != null)
                {
                    AudioManager.Instance.PlaySfx(theme.maxTierSfx, 1f, 0.95f);
                }
            }
            else
            {
                int nextIndex = _info.fruitIndex + 1;
                if (FruitSelector.Instance != null)
                {
                    FruitSelector.Instance.SpawnPhysicsFruit(nextIndex, middlePos, transform.parent, isMergedSpawn: true);
                }
                if (MergeJuiceFX.Instance != null)
                {
                    var nextTier = theme != null ? theme.GetTier(nextIndex) : null;
                    Color burstColor = nextTier != null ? nextTier.mergeParticleColor : _info.mergeParticleColor;
                    MergeJuiceFX.Instance.SpawnBurst(middlePos, burstColor, 14, 1.0f + nextIndex * 0.08f);
                }
                if (theme != null && theme.mergeSfx != null)
                {
                    float pitch = Mathf.Clamp(1.18f - _info.fruitIndex * 0.035f, 0.72f, 1.25f);
                    AudioManager.Instance.PlaySfx(theme.mergeSfx, pitch, 0.85f);
                }
            }

            Destroy(otherObj);
            Destroy(gameObject);
        }
    }
}
