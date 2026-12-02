using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SuikaMerge.Core;

namespace SuikaMerge.Gameplay
{
    public class FruitSelector : MonoBehaviour
    {
        public static FruitSelector Instance { get; private set; }

        [SerializeField] private Image nextFruitImage;
        [SerializeField] private PhysicsMaterial2D defaultPhysicsMaterial;

        public GameObject NextFruitPreviewPrefab { get; private set; }
        public int NextFruitIndex { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public GameThemeSO Theme => ThemeManager.Instance.ActiveTheme;

        public int PickRandomStartingIndex()
        {
            var theme = Theme;
            if (theme == null || theme.TierCount == 0) return 0;
            int maxStart = Mathf.Clamp(theme.highestStartingIndex, 0, theme.TierCount - 1);
            return Random.Range(0, maxStart + 1);
        }

        public void PickNextFruit()
        {
            NextFruitIndex = PickRandomStartingIndex();
            var theme = Theme;
            if (theme == null) return;

            var tier = theme.GetTier(NextFruitIndex);
            if (tier != null)
            {
                NextFruitPreviewPrefab = tier.optionalPreviewPrefab;
                if (nextFruitImage != null)
                {
                    nextFruitImage.sprite = tier.sprite;
                    nextFruitImage.preserveAspect = true;
                    nextFruitImage.enabled = tier.sprite != null;
                    if (gameObject.activeInHierarchy)
                    {
                        StopCoroutine(nameof(PulseNextBubbleIcon));
                        StartCoroutine(nameof(PulseNextBubbleIcon));
                    }
                }
            }
        }

        public GameObject SpawnPreviewFruit(int tierIndex, Transform parent, Vector3 worldPos)
        {
            var theme = Theme;
            var tier = theme != null ? theme.GetTier(tierIndex) : null;
            if (tier == null) return null;

            GameObject go;
            if (tier.optionalPreviewPrefab != null)
            {
                go = Instantiate(tier.optionalPreviewPrefab, worldPos, Quaternion.identity, parent);
            }
            else
            {
                go = new GameObject($"Preview_{tier.itemName}");
                go.transform.SetParent(parent, false);
                go.transform.position = worldPos;
                go.transform.localScale = Vector3.one * tier.scale;

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = tier.sprite;
                sr.sortingOrder = 10;

                var col = go.AddComponent<CircleCollider2D>();
                col.radius = tier.colliderRadius;
                col.offset = tier.colliderOffset;
                col.isTrigger = true;

                var si = go.AddComponent<SpriteIndex>();
                si.index = tier.tierIndex;
            }

            var spriteIdx = go.GetComponent<SpriteIndex>() ?? go.AddComponent<SpriteIndex>();
            spriteIdx.index = tier.tierIndex;
            return go;
        }

        public GameObject SpawnPhysicsFruit(int tierIndex, Vector3 worldPos, Transform parent, bool isMergedSpawn)
        {
            var theme = Theme;
            var tier = theme != null ? theme.GetTier(tierIndex) : null;
            if (tier == null) return null;

            GameObject go;
            if (tier.optionalPhysicsPrefab != null)
            {
                go = Instantiate(tier.optionalPhysicsPrefab, worldPos, Quaternion.identity, parent);
            }
            else
            {
                go = new GameObject($"{tier.tierIndex + 1:00}_{tier.itemName}");
                go.transform.SetParent(parent, true);
                go.transform.position = worldPos;
                go.transform.localScale = Vector3.one * tier.scale;

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = tier.sprite;
                sr.sortingOrder = 5 + tier.tierIndex;

                var rb = go.AddComponent<Rigidbody2D>();
                rb.mass = tier.mass;
                rb.gravityScale = 1.6f;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;

                var col = go.AddComponent<CircleCollider2D>();
                col.radius = tier.colliderRadius;
                col.offset = tier.colliderOffset;
                col.sharedMaterial = defaultPhysicsMaterial;

                go.AddComponent<FruitInfo>();
                go.AddComponent<FruitCombiner>();
                go.AddComponent<TriggerLoss>();
                if (!isMergedSpawn)
                {
                    go.AddComponent<ColliderInformer>();
                }
            }

            var info = go.GetComponent<FruitInfo>() ?? go.AddComponent<FruitInfo>();
            info.fruitIndex = tier.tierIndex;
            info.pointsWhenAnnihilated = tier.pointsOnMerge;
            info.fruitMass = tier.mass;
            info.itemName = tier.itemName;
            info.mergeParticleColor = tier.mergeParticleColor;
            info.hasCollidedOnce = isMergedSpawn;
            info.spawnTime = Time.time;

            var rigid = go.GetComponent<Rigidbody2D>();
            if (rigid != null && tier.mass > 0f)
            {
                rigid.mass = tier.mass;
            }

            if (isMergedSpawn)
            {
                var informer = go.GetComponent<ColliderInformer>();
                if (informer != null) Destroy(informer);
                info.PlayMergePopAnimation();
            }

            return go;
        }

        public float GetTierWorldRadius(int tierIndex)
        {
            var theme = Theme;
            var tier = theme != null ? theme.GetTier(tierIndex) : null;
            return tier != null ? tier.WorldRadius : 0.25f;
        }

        private IEnumerator PulseNextBubbleIcon()
        {
            if (nextFruitImage == null) yield break;
            Transform t = nextFruitImage.transform;
            Vector3 baseScale = Vector3.one;
            float elapsed = 0f;
            float dur = 0.16f;
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.Clamp01(elapsed / dur);
                float s = u < 0.5f ? Mathf.Lerp(0.75f, 1.12f, u * 2f) : Mathf.Lerp(1.12f, 1.0f, (u - 0.5f) * 2f);
                t.localScale = baseScale * s;
                yield return null;
            }
            t.localScale = baseScale;
        }
    }
}
