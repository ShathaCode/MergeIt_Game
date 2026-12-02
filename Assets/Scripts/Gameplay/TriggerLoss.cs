using UnityEngine;

namespace SuikaMerge.Gameplay
{
    public class TriggerLoss : MonoBehaviour
    {
        private float _timer = 0f;
        private FruitInfo _info;

        private void Awake()
        {
            _info = GetComponent<FruitInfo>();
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (!collision.CompareTag("GameOverTrigger")) return;
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;

            // Ignore newly dropped fruit passing through the top line before colliding inside the box
            if (_info != null && !_info.hasCollidedOnce && (Time.time - _info.spawnTime) < 0.85f)
                return;

            _timer += Time.deltaTime;
            float limit = Mathf.Max(0.2f, GameManager.Instance.timeTillGameOver);
            GameManager.Instance.ReportDangerProgress(_timer / limit);

            if (_timer >= limit)
            {
                GameManager.Instance.GameOver();
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("GameOverTrigger"))
            {
                _timer = 0f;
            }
        }
    }
}
