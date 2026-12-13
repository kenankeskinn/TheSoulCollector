using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheSoulCollector.UI
{
    public class AbilitySlotView : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField, Range(0f, 1f)] private float dimmedAlpha = 0.38f;
        [SerializeField] private Color idleLabelColor = new Color(0.314f, 0.239f, 0.565f, 1f);
        [SerializeField] private Color activeLabelColor = new Color(0.784f, 0.765f, 0.843f, 1f);
        [SerializeField] private string valueFormat = "{0}m";

        [Header("Sprites")]
        [SerializeField] private Sprite readySprite;
        [SerializeField] private Sprite activeSprite;
        [SerializeField] private Sprite lockedSprite;
        [SerializeField] private Sprite timerArcSprite;
        [SerializeField] private Sprite timerArcCriticalSprite;

        [Header("References")]
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image body;
        [SerializeField] private Image timerArc;
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text value;

        private int _shownValue = -1;

        public void Show(AbilitySlotState state, float timerFraction, bool critical, int displayedValue)
        {
            bool active = state == AbilitySlotState.Active;
            bool dimmed = state == AbilitySlotState.Cooldown || state == AbilitySlotState.Locked;

            body.sprite = SpriteFor(state);
            group.alpha = dimmed ? dimmedAlpha : 1f;
            label.color = active ? activeLabelColor : idleLabelColor;

            timerArc.enabled = timerFraction > 0f;
            timerArc.sprite = critical ? timerArcCriticalSprite : timerArcSprite;
            timerArc.fillAmount = timerFraction;

            ShowValue(active ? displayedValue : 0);
        }

        private Sprite SpriteFor(AbilitySlotState state)
        {
            switch (state)
            {
                case AbilitySlotState.Active:
                    return activeSprite;
                case AbilitySlotState.Locked:
                    return lockedSprite;
                default:
                    return readySprite;
            }
        }

        private void ShowValue(int displayedValue)
        {
            if (displayedValue == _shownValue)
            {
                return;
            }

            _shownValue = displayedValue;
            value.text = displayedValue > 0 ? string.Format(valueFormat, displayedValue) : string.Empty;
        }
    }
}
