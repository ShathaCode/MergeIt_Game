using UnityEngine;

namespace SuikaMerge.Gameplay
{
    /// <summary>
    /// Scales the background sprite so it always covers the whole camera view,
    /// on any screen size or aspect ratio, for every theme's background.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(SpriteRenderer))]
    public class BackgroundFitter : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float extraScale = 1.02f;

        private SpriteRenderer _spriteRenderer;

        private void OnEnable()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            Fit();
        }

        private void LateUpdate()
        {
            Fit();
        }

        private void Fit()
        {
            if (_spriteRenderer == null || _spriteRenderer.sprite == null) return;

            Camera cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null || !cam.orthographic) return;

            float viewHeight = cam.orthographicSize * 2f;
            float viewWidth = viewHeight * cam.aspect;
            Vector2 spriteSize = _spriteRenderer.sprite.bounds.size;
            if (spriteSize.x <= 0f || spriteSize.y <= 0f) return;

            float scale = Mathf.Max(viewWidth / spriteSize.x, viewHeight / spriteSize.y) * extraScale;
            Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
            Vector3 newScale = new Vector3(scale / parentScale.x, scale / parentScale.y, 1f);

            Vector3 camPos = cam.transform.position;
            Vector3 newPos = new Vector3(camPos.x, camPos.y, transform.position.z);

            // only write when something changed, so the scene is not marked dirty every frame
            if ((transform.localScale - newScale).sqrMagnitude > 0.000001f) transform.localScale = newScale;
            if ((transform.position - newPos).sqrMagnitude > 0.000001f) transform.position = newPos;
        }
    }
}
