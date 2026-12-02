using UnityEngine;

namespace SuikaMerge.UI
{
    public class BubbleFloat : MonoBehaviour
    {
        [SerializeField] private float amplitude = 9f;
        [SerializeField] private float speed = 1.6f;
        [SerializeField] private float phaseOffset = 0f;

        private RectTransform _rt;
        private Vector2 _baseAnchoredPos;

        private void Awake()
        {
            _rt = GetComponent<RectTransform>();
            if (_rt != null) _baseAnchoredPos = _rt.anchoredPosition;
        }

        private void Update()
        {
            if (_rt == null) return;
            float dy = Mathf.Sin(Time.unscaledTime * speed + phaseOffset) * amplitude;
            _rt.anchoredPosition = new Vector2(_baseAnchoredPos.x, _baseAnchoredPos.y + dy);
        }
    }
}
