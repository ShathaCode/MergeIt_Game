using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SuikaMerge.Core;

namespace SuikaMerge.Gameplay
{
    public class MergeJuiceFX : MonoBehaviour
    {
        public static MergeJuiceFX Instance { get; private set; }

        [SerializeField] private Sprite particleSprite;
        [SerializeField] private Canvas worldPopupCanvas;

        private Font _uiFont;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        public void SetParticleSprite(Sprite sprite)
        {
            if (sprite != null) particleSprite = sprite;
        }

        public void SpawnBurst(Vector3 worldPos, Color color, int count = 14, float scaleMultiplier = 1f)
        {
            Sprite spr = particleSprite;
            if (spr == null && ThemeManager.Instance.ActiveTheme != null)
            {
                spr = ThemeManager.Instance.ActiveTheme.particleSprite;
            }
            if (spr == null) return;

            for (int i = 0; i < count; i++)
            {
                float angle = (i / (float)count) * Mathf.PI * 2f + Random.Range(-0.22f, 0.22f);
                float speed = Random.Range(1.4f, 3.6f) * Mathf.Clamp(scaleMultiplier, 0.8f, 1.8f);
                Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
                float size = Random.Range(0.16f, 0.34f) * Mathf.Clamp(scaleMultiplier, 0.85f, 1.5f);
                StartCoroutine(AnimateParticle(worldPos, vel, color, size, spr));
            }
        }

        public void SpawnScorePopup(Vector3 worldPos, int points)
        {
            if (worldPopupCanvas == null || points <= 0) return;

            var go = new GameObject("ScorePopup");
            go.transform.SetParent(worldPopupCanvas.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(180f, 70f);
            rt.position = worldPos + Vector3.up * 0.15f;
            rt.localScale = Vector3.one * 0.01f;

            var txt = go.AddComponent<Text>();
            txt.font = _uiFont;
            txt.fontSize = 44;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.text = "+" + points;
            txt.color = new Color(1f, 0.96f, 0.55f, 1f);
            txt.raycastTarget = false;

            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.38f, 0.22f, 0.05f, 0.95f);
            outline.effectDistance = new Vector2(2f, -2f);

            StartCoroutine(AnimatePopup(rt, txt));
        }

        private IEnumerator AnimateParticle(Vector3 startPos, Vector2 velocity, Color color, float size, Sprite spr)
        {
            var go = new GameObject("MergeSpark");
            go.transform.position = startPos;
            go.transform.localScale = Vector3.one * size;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spr;
            sr.color = color;
            sr.sortingOrder = 40;

            float elapsed = 0f;
            float duration = Random.Range(0.28f, 0.44f);
            Vector3 pos = startPos;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.Clamp01(elapsed / duration);
                pos += (Vector3)(velocity * Time.deltaTime);
                velocity *= (1f - 3.2f * Time.deltaTime);
                go.transform.position = pos;
                go.transform.localScale = Vector3.one * (size * (1f - u * 0.7f));
                Color c = color;
                c.a = 1f - u;
                sr.color = c;
                yield return null;
            }

            Destroy(go);
        }

        private IEnumerator AnimatePopup(RectTransform rt, Text txt)
        {
            float elapsed = 0f;
            float duration = 0.65f;
            Vector3 startPos = rt.position;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.Clamp01(elapsed / duration);
                rt.position = startPos + Vector3.up * (u * 0.75f);
                Color c = txt.color;
                c.a = u < 0.55f ? 1f : Mathf.Lerp(1f, 0f, (u - 0.55f) / 0.45f);
                txt.color = c;
                yield return null;
            }

            Destroy(rt.gameObject);
        }
    }
}
