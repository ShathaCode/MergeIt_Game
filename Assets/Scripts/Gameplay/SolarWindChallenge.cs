using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SuikaMerge.Core;

namespace SuikaMerge.Gameplay
{
    /// <summary>
    /// Theme challenge: Solar Wind (used by the Space theme).
    /// Every few seconds a warning appears, then a gust pushes every item in the box
    /// left or right. Gusts get stronger and more frequent as the score goes up.
    /// All numbers come from the active GameThemeSO, so any theme can turn it on.
    /// </summary>
    public class SolarWindChallenge : MonoBehaviour
    {
        [SerializeField] private Transform itemsContainer;
        [SerializeField] private Text warningText;

        public bool IsBlowing { get; private set; }

        private GameThemeSO _theme;
        private float _direction;        // -1 = left, +1 = right
        private float _gustStrength;     // current push, eased in and out
        private Coroutine _loopRoutine;

        private void Start()
        {
            _theme = ThemeManager.Instance.ActiveTheme;
            if (warningText != null) warningText.gameObject.SetActive(false);

            if (_theme == null || !_theme.solarWindEnabled)
            {
                enabled = false;
                return;
            }

            _loopRoutine = StartCoroutine(WindLoop());
        }

        private IEnumerator WindLoop()
        {
            yield return new WaitForSeconds(_theme.solarWindFirstDelay);

            while (true)
            {
                if (GameManager.Instance != null && GameManager.Instance.IsGameOver) yield break;

                _direction = Random.value < 0.5f ? -1f : 1f;
                yield return StartCoroutine(ShowWarning());
                yield return StartCoroutine(BlowGust());

                yield return new WaitForSeconds(Mathf.Lerp(_theme.solarWindIntervalMax, _theme.solarWindIntervalMin, Difficulty()));
            }
        }

        private IEnumerator ShowWarning()
        {
            if (warningText == null)
            {
                yield return new WaitForSeconds(_theme.solarWindWarningTime);
                yield break;
            }

            warningText.text = _direction < 0f ? "<<  SOLAR WIND  <<" : ">>  SOLAR WIND  >>";
            warningText.gameObject.SetActive(true);

            float elapsed = 0f;
            while (elapsed < _theme.solarWindWarningTime)
            {
                elapsed += Time.deltaTime;
                Color c = warningText.color;
                c.a = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(elapsed * 8f));   // blink
                warningText.color = c;
                yield return null;
            }
        }

        private IEnumerator BlowGust()
        {
            float peak = Mathf.Lerp(_theme.solarWindStrength, _theme.solarWindMaxStrength, Difficulty());
            float duration = Mathf.Max(0.1f, _theme.solarWindDuration);
            IsBlowing = true;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                _gustStrength = peak * Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI);   // ease in / out
                yield return null;
            }

            _gustStrength = 0f;
            IsBlowing = false;
            if (warningText != null) warningText.gameObject.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (!IsBlowing || itemsContainer == null) return;
            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver)) return;

            // same push for every item, whatever its mass
            Vector2 push = new Vector2(_direction * _gustStrength, 0f);
            foreach (var rb in itemsContainer.GetComponentsInChildren<Rigidbody2D>())
            {
                rb.AddForce(push * rb.mass, ForceMode2D.Force);
            }
        }

        private float Difficulty()
        {
            if (GameManager.Instance == null || _theme.solarWindFullDifficultyScore <= 0) return 0f;
            return Mathf.Clamp01(GameManager.Instance.CurrentScore / (float)_theme.solarWindFullDifficultyScore);
        }

        private void OnDisable()
        {
            if (_loopRoutine != null) StopCoroutine(_loopRoutine);
            IsBlowing = false;
            if (warningText != null) warningText.gameObject.SetActive(false);
        }
    }
}
