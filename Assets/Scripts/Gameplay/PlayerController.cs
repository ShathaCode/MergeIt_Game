using UnityEngine;

namespace SuikaMerge.Gameplay
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 7.5f;
        [SerializeField] private BoxCollider2D boundaries;
        [SerializeField] private Transform fruitThrowTransform;

        private float _leftBound = -2.8f;
        private float _rightBound = 2.8f;
        private float _startingLeftBound = -2.8f;
        private float _startingRightBound = 2.8f;
        private float _offset = 0f;

        private void Awake()
        {
            if (boundaries != null)
            {
                _startingLeftBound = boundaries.bounds.min.x;
                _startingRightBound = boundaries.bounds.max.x;
                _leftBound = _startingLeftBound;
                _rightBound = _startingRightBound;
            }
            if (fruitThrowTransform != null)
            {
                _offset = transform.position.x - fruitThrowTransform.position.x;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
                return;

            Vector3 pos = transform.position;

            if (UserInput.UseMousePosition)
            {
                float desiredX = UserInput.TargetMouseWorldX + _offset;
                pos.x = Mathf.Clamp(desiredX, _leftBound, _rightBound);
            }
            else if (Mathf.Abs(UserInput.MoveInput) > 0.01f)
            {
                pos.x = Mathf.Clamp(pos.x + UserInput.MoveInput * moveSpeed * Time.deltaTime, _leftBound, _rightBound);
            }
            else
            {
                pos.x = Mathf.Clamp(pos.x, _leftBound, _rightBound);
            }

            transform.position = pos;
        }

        public void ChangeBoundary(float extraWidth)
        {
            if (boundaries != null)
            {
                _startingLeftBound = boundaries.bounds.min.x;
                _startingRightBound = boundaries.bounds.max.x;
            }

            float margin = extraWidth + 0.05f;
            _leftBound = _startingLeftBound + margin + _offset;
            _rightBound = _startingRightBound - margin + _offset;

            if (_leftBound > _rightBound)
            {
                float mid = (_leftBound + _rightBound) * 0.5f;
                _leftBound = mid;
                _rightBound = mid;
            }

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, _leftBound, _rightBound);
            transform.position = pos;
        }
    }
}
