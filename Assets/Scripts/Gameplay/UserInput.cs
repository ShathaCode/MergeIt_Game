using UnityEngine;
using UnityEngine.EventSystems;
using SuikaMerge.Core;

namespace SuikaMerge.Gameplay
{
    public class UserInput : MonoBehaviour
    {
        public static float MoveInput { get; private set; }
        public static bool UseMousePosition { get; private set; }
        public static float TargetMouseWorldX { get; private set; }
        public static bool IsThrowPressed { get; private set; }

        private Vector3 _lastMousePos;
        private Camera _cam;

        private void Awake()
        {
            _cam = Camera.main;
            _lastMousePos = Input.mousePosition;
            MoveInput = 0f;
            UseMousePosition = false;
            IsThrowPressed = false;
        }

        private void Update()
        {
            if (_cam == null) _cam = Camera.main;

            var mode = GameSettings.CurrentControlMode;
            bool allowKeyboard = mode == ControlMode.Both || mode == ControlMode.KeyboardOnly;
            bool allowMouse = mode == ControlMode.Both || mode == ControlMode.MouseOnly;

            float kbHorizontal = 0f;
            if (allowKeyboard)
            {
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) kbHorizontal -= 1f;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) kbHorizontal += 1f;
            }
            MoveInput = kbHorizontal;

            if (Mathf.Abs(kbHorizontal) > 0.01f)
            {
                UseMousePosition = false;
            }

            bool mouseMoved = (Input.mousePosition - _lastMousePos).sqrMagnitude > 4f;
            _lastMousePos = Input.mousePosition;

            bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            bool mouseClicked = allowMouse && Input.GetMouseButtonDown(0) && !pointerOverUi;

            if (allowMouse && _cam != null && (mouseMoved || mouseClicked))
            {
                if (IsMouseInsideScreen(Input.mousePosition))
                {
                    Vector3 world = _cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -_cam.transform.position.z));
                    TargetMouseWorldX = world.x;
                    UseMousePosition = true;
                }
            }

            bool kbThrow = allowKeyboard && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow));
            IsThrowPressed = kbThrow || mouseClicked;
        }

        private static bool IsMouseInsideScreen(Vector3 pos)
        {
            return pos.x >= 0f && pos.x <= Screen.width && pos.y >= 0f && pos.y <= Screen.height;
        }
    }
}
