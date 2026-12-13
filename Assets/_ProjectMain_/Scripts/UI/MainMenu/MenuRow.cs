using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheSoulCollector.UI
{
    public class MenuRow : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        [Header("Settings")]
        [SerializeField] private MenuRowAction action;
        [SerializeField] private float chevronGap = 18f;

        [Header("References")]
        [SerializeField] private MenuScreen screen;
        [SerializeField] private RectTransform rect;
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text valueLabel;
        [SerializeField] private CanvasGroup[] arrows;
        [SerializeField] private RectTransform chevron;

        [Header("Slider")]
        [SerializeField] private RectTransform sliderTrack;
        [SerializeField] private RectTransform sliderFill;
        [SerializeField] private RectTransform sliderHandle;
        [SerializeField] private Image sliderFillImage;
        [SerializeField] private Image sliderHandleImage;

        public MenuRowAction Action => action;
        public RectTransform Rect => rect;

        public void SetSelected(bool selected, MenuRowStyle style)
        {
            label.font = style.Font(selected);
            label.color = style.LabelColor(selected);

            if (valueLabel != null && sliderTrack == null)
            {
                valueLabel.color = style.ValueColor(selected);
            }

            foreach (CanvasGroup arrow in arrows)
            {
                arrow.alpha = style.ArrowAlpha(selected);
            }

            if (chevron != null)
            {
                label.ForceMeshUpdate();
                chevron.anchoredPosition = new Vector2(label.preferredWidth + chevronGap, chevron.anchoredPosition.y);
            }

            if (sliderTrack != null)
            {
                sliderFillImage.color = style.FillColor(selected);
                sliderHandleImage.color = style.HandleColor(selected);
            }
        }

        public void SetValue(string text)
        {
            valueLabel.text = text;
        }

        public void SetSlider(int percent, int maxPercent)
        {
            float width = sliderTrack.rect.width * percent / maxPercent;
            sliderFill.sizeDelta = new Vector2(width, sliderFill.sizeDelta.y);
            sliderHandle.anchoredPosition = new Vector2(sliderTrack.anchoredPosition.x + width, sliderHandle.anchoredPosition.y);
            valueLabel.text = percent.ToString();
        }

        public void Step(int direction)
        {
            screen.StepRow(this, direction);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            screen.HoverRow(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            screen.ClickRow(this);
        }
    }
}
