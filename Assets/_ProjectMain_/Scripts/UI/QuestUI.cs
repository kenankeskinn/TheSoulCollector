using TheSoulCollector.Gameplay;
using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class QuestUI : MonoBehaviour
    {
        [Header("Popup Settings")]
        [SerializeField] private float popupFadeDuration = 0.5f;
        [SerializeField] private float popupHoldDuration = 4f;

        [Header("References")]
        [SerializeField] private QuestTracker tracker;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;

        [Header("Popup References")]
        [SerializeField] private CanvasGroup popup;
        [SerializeField] private TMP_Text popupDescription;

        private float popupTime = -1f;

        private void OnEnable()
        {
            tracker.Changed += OnQuestChanged;
            Refresh();
        }

        private void OnDisable()
        {
            tracker.Changed -= OnQuestChanged;
            HidePopup();
        }

        private void Update()
        {
            if (popupTime < 0f)
            {
                return;
            }

            popupTime += Time.unscaledDeltaTime;
            float fadeOutStart = popupFadeDuration + popupHoldDuration;

            if (popupTime >= fadeOutStart + popupFadeDuration)
            {
                HidePopup();
                return;
            }

            float fadeIn = popupTime / popupFadeDuration;
            float fadeOut = 1f - (popupTime - fadeOutStart) / popupFadeDuration;
            popup.alpha = Mathf.Clamp01(Mathf.Min(fadeIn, fadeOut));
        }

        private void OnQuestChanged()
        {
            Refresh();

            if (tracker.Current == null)
            {
                HidePopup();
                return;
            }

            popupDescription.text = tracker.Current.Description;
            popup.alpha = 0f;
            popup.gameObject.SetActive(true);
            popupTime = 0f;
        }

        private void HidePopup()
        {
            popupTime = -1f;
            popup.gameObject.SetActive(false);
        }

        private void Refresh()
        {
            QuestData quest = tracker.Current;
            panel.SetActive(quest != null);

            if (quest == null)
            {
                return;
            }

            title.text = quest.Title;
            description.text = quest.Description;
        }
    }
}
