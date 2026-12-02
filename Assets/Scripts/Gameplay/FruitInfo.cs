using System.Collections;
using UnityEngine;

namespace SuikaMerge.Gameplay
{
    public class FruitInfo : MonoBehaviour
    {
        public int fruitIndex = 0;
        public int pointsWhenAnnihilated = 1;
        public float fruitMass = 1f;
        public string itemName = "Cherry";
        public Color mergeParticleColor = new Color(1f, 0.4f, 0.5f, 1f);

        [HideInInspector] public bool hasCollidedOnce = false;
        [HideInInspector] public float spawnTime = 0f;

        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            spawnTime = Time.time;
            if (_rb != null && fruitMass > 0f)
            {
                _rb.mass = fruitMass;
            }
        }

        public void PlayMergePopAnimation()
        {
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(PopRoutine(transform.localScale));
            }
        }

        private IEnumerator PopRoutine(Vector3 targetScale)
        {
            float t = 0f;
            float dur = 0.16f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                float factor = u < 0.65f
                    ? Mathf.Lerp(0.65f, 1.09f, u / 0.65f)
                    : Mathf.Lerp(1.09f, 1.0f, (u - 0.65f) / 0.35f);
                transform.localScale = targetScale * factor;
                yield return null;
            }
            transform.localScale = targetScale;
        }
    }
}
