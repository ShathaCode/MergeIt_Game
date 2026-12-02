using UnityEngine;
using UnityEngine.UI;

namespace SuikaMerge.UI
{
    [ExecuteAlways]
    public class RadialLayoutGroup : LayoutGroup
    {
        public float fDistance = 128f;
        [Range(0f, 360f)] public float minAngle = 0f;
        [Range(0f, 360f)] public float maxAngle = 360f;
        [Range(0f, 360f)] public float startAngle = 60f;
        public bool clockwise = true;

        protected override void OnEnable()
        {
            base.OnEnable();
            CalculateRadial();
        }

        public override void SetLayoutHorizontal() { }
        public override void SetLayoutVertical() { }

        public override void CalculateLayoutInputVertical()
        {
            CalculateRadial();
        }

        public override void CalculateLayoutInputHorizontal()
        {
            CalculateRadial();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            CalculateRadial();
        }
#endif

        public void CalculateRadial()
        {
            m_Tracker.Clear();
            if (transform.childCount == 0) return;

            int count = transform.childCount;
            float totalSpan = Mathf.Abs(maxAngle - minAngle);
            float step = count > 0 ? totalSpan / count : 0f;
            float currentAngle = startAngle;

            for (int i = 0; i < count; i++)
            {
                RectTransform child = transform.GetChild(i) as RectTransform;
                if (child == null) continue;

                m_Tracker.Add(this, child,
                    DrivenTransformProperties.Anchors |
                    DrivenTransformProperties.AnchoredPosition |
                    DrivenTransformProperties.Pivot);

                float rad = currentAngle * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * fDistance;
                child.localPosition = pos;
                child.anchorMin = child.anchorMax = child.pivot = new Vector2(0.5f, 0.5f);

                currentAngle += clockwise ? -step : step;
            }
        }
    }
}
