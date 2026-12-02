using UnityEngine;

namespace SuikaMerge.Gameplay
{
    [RequireComponent(typeof(LineRenderer))]
    public class AimLineController : MonoBehaviour
    {
        [SerializeField] private Transform fruitThrowTransform;
        [SerializeField] private Transform bottomTransform;

        private LineRenderer _lineRenderer;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            if (_lineRenderer != null)
            {
                _lineRenderer.positionCount = 2;
                _lineRenderer.useWorldSpace = true;
            }
        }

        private void LateUpdate()
        {
            UpdateLine();
        }

        private void OnValidate()
        {
            if (_lineRenderer == null) _lineRenderer = GetComponent<LineRenderer>();
            UpdateLine();
        }

        public void SetVisible(bool visible)
        {
            if (_lineRenderer != null)
            {
                _lineRenderer.enabled = visible;
            }
        }

        public void SetLineColor(Color color)
        {
            if (_lineRenderer != null)
            {
                _lineRenderer.startColor = color;
                _lineRenderer.endColor = color;
            }
        }

        private void UpdateLine()
        {
            if (_lineRenderer == null || fruitThrowTransform == null || bottomTransform == null) return;
            float x = fruitThrowTransform.position.x;
            float topY = fruitThrowTransform.position.y;
            float botY = bottomTransform.position.y;
            _lineRenderer.SetPosition(0, new Vector3(x, topY, 0.2f));
            _lineRenderer.SetPosition(1, new Vector3(x, botY, 0.2f));
        }
    }
}
