using System.Collections;
using UnityEngine;
using SuikaMerge.Core;

namespace SuikaMerge.Gameplay
{
    public class ThrowFruitController : MonoBehaviour
    {
        public static ThrowFruitController Instance { get; private set; }

        [SerializeField] private Transform fruitTransform;
        [SerializeField] private Transform parentAfterThrow;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private AimLineController aimLineController;
        [SerializeField] private FruitSelector selector;

        public GameObject CurrentThrowFruit { get; private set; }
        public bool CanThrow { get; set; } = true;

        private Coroutine _fallbackWaitRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            if (selector == null) selector = FruitSelector.Instance;
            int firstIndex = selector.PickRandomStartingIndex();
            SpawnInHand(firstIndex);
            selector.PickNextFruit();
        }

        private void Update()
        {
            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
                return;

            if (UserInput.IsThrowPressed && CanThrow && CurrentThrowFruit != null)
            {
                ThrowCurrentFruit();
            }
        }

        public void ThrowCurrentFruit()
        {
            if (!CanThrow || CurrentThrowFruit == null) return;

            var idxComp = CurrentThrowFruit.GetComponent<SpriteIndex>();
            int index = idxComp != null ? idxComp.index : 0;

            Vector3 spawnPos = fruitTransform != null ? fruitTransform.position : CurrentThrowFruit.transform.position;
            Destroy(CurrentThrowFruit);
            CurrentThrowFruit = null;

            CanThrow = false;
            if (aimLineController != null) aimLineController.SetVisible(false);

            selector.SpawnPhysicsFruit(index, spawnPos, parentAfterThrow, isMergedSpawn: false);

            var theme = ThemeManager.Instance.ActiveTheme;
            if (theme != null && theme.dropSfx != null)
            {
                AudioManager.Instance.PlaySfx(theme.dropSfx, Random.Range(0.95f, 1.06f), 0.75f);
            }

            if (_fallbackWaitRoutine != null) StopCoroutine(_fallbackWaitRoutine);
            _fallbackWaitRoutine = StartCoroutine(FallbackReloadDelay(0.65f));
        }

        public void NotifyFruitLanded()
        {
            if (CanThrow || (GameManager.Instance != null && GameManager.Instance.IsGameOver))
                return;

            if (_fallbackWaitRoutine != null)
            {
                StopCoroutine(_fallbackWaitRoutine);
                _fallbackWaitRoutine = null;
            }

            int nextIndex = selector.NextFruitIndex;
            SpawnInHand(nextIndex);
            selector.PickNextFruit();
            CanThrow = true;
            if (aimLineController != null) aimLineController.SetVisible(true);
        }

        private void SpawnInHand(int tierIndex)
        {
            if (CurrentThrowFruit != null) Destroy(CurrentThrowFruit);
            Vector3 pos = fruitTransform != null ? fruitTransform.position : transform.position;
            CurrentThrowFruit = selector.SpawnPreviewFruit(tierIndex, fruitTransform, pos);
            float radius = selector.GetTierWorldRadius(tierIndex);
            if (playerController != null)
            {
                playerController.ChangeBoundary(radius);
            }
        }

        private IEnumerator FallbackReloadDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            NotifyFruitLanded();
        }
    }
}
