using UnityEngine;

namespace TheSoulCollector.UI
{
    public class ScreenFadeUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CanvasGroup group;

        private float target;
        private float speed;

        private void Update()
        {
            if (group.alpha == target)
            {
                return;
            }

            group.alpha = Mathf.MoveTowards(group.alpha, target, speed * Time.unscaledDeltaTime);
            group.gameObject.SetActive(group.alpha > 0f || target > 0f);
        }

        public void SetAlpha(float alpha)
        {
            target = alpha;
            group.alpha = alpha;
            group.gameObject.SetActive(alpha > 0f);
        }

        public void FadeTo(float alpha, float duration)
        {
            target = alpha;
            speed = duration > 0f ? 1f / duration : float.MaxValue;
            group.gameObject.SetActive(true);
        }
    }
}
