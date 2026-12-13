using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class LevelFailUI : MonoBehaviour
    {
        [Header("Reveal")]
        [SerializeField] private float revealDuration = 1.2f;
        [SerializeField] private float titleStartScale = 1.25f;
        [SerializeField] private float promptPulseSpeed = 2.5f;
        [SerializeField, Range(0f, 1f)] private float promptMinAlpha = 0.35f;

        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private GameObject content;
        [SerializeField] private TMP_Text reasonLabel;
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private RectTransform titleTransform;
        [SerializeField] private CanvasGroup reasonGroup;
        [SerializeField] private CanvasGroup promptGroup;

        private float revealTime;

        private void Update()
        {
            if (!content.activeSelf)
            {
                return;
            }

            revealTime += Time.unscaledDeltaTime;
            float title = Mathf.Clamp01(revealTime / revealDuration);
            float eased = 1f - (1f - title) * (1f - title);
            titleGroup.alpha = eased;
            titleTransform.localScale = Vector3.one * Mathf.Lerp(titleStartScale, 1f, eased);
            reasonGroup.alpha = Mathf.Clamp01((revealTime - revealDuration * 0.5f) / revealDuration);

            float prompt = Mathf.Clamp01((revealTime - revealDuration) / revealDuration);
            float pulse = Mathf.Lerp(promptMinAlpha, 1f, 0.5f + 0.5f * Mathf.Cos((revealTime - revealDuration) * promptPulseSpeed));
            promptGroup.alpha = prompt * pulse;
        }

        public void Show(string reason)
        {
            reasonLabel.text = reason;
            group.alpha = 0f;
            content.SetActive(false);
            panel.SetActive(true);
        }

        public void SetFade(float amount)
        {
            group.alpha = amount;
        }

        public void ShowContent()
        {
            revealTime = 0f;
            titleGroup.alpha = 0f;
            reasonGroup.alpha = 0f;
            promptGroup.alpha = 0f;
            content.SetActive(true);
        }

        public void Hide()
        {
            panel.SetActive(false);
        }
    }
}
