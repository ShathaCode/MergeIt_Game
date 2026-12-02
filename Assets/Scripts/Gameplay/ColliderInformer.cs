using UnityEngine;

namespace SuikaMerge.Gameplay
{
    public class ColliderInformer : MonoBehaviour
    {
        private bool _wasCombinedIn = false;
        private FruitInfo _info;

        private void Awake()
        {
            _info = GetComponent<FruitInfo>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_wasCombinedIn) return;
            _wasCombinedIn = true;

            if (_info != null)
            {
                _info.hasCollidedOnce = true;
            }

            if (ThrowFruitController.Instance != null)
            {
                ThrowFruitController.Instance.NotifyFruitLanded();
            }

            Destroy(this);
        }
    }
}
