using System;
using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    [Serializable]
    public class MenuRowStyle
    {
        [SerializeField] private TMP_FontAsset selectedFont;
        [SerializeField] private TMP_FontAsset normalFont;
        [SerializeField] private Color selectedColor = new Color(0.467f, 0.776f, 1f, 1f);
        [SerializeField] private Color normalColor = new Color(0.62f, 0.66f, 0.72f, 0.72f);
        [SerializeField] private Color selectedValueColor = new Color(0.898f, 0.969f, 1f, 1f);
        [SerializeField] private Color normalValueColor = new Color(0.62f, 0.66f, 0.72f, 0.8f);
        [SerializeField, Range(0f, 1f)] private float selectedArrowAlpha = 1f;
        [SerializeField, Range(0f, 1f)] private float normalArrowAlpha = 0.6f;
        [SerializeField] private Color selectedFillColor = new Color(0.467f, 0.776f, 1f, 0.95f);
        [SerializeField] private Color normalFillColor = new Color(0.467f, 0.776f, 1f, 0.55f);
        [SerializeField] private Color selectedHandleColor = new Color(0.898f, 0.969f, 1f, 1f);
        [SerializeField] private Color normalHandleColor = new Color(0.749f, 0.898f, 1f, 0.7f);

        public TMP_FontAsset Font(bool selected) => selected ? selectedFont : normalFont;
        public Color LabelColor(bool selected) => selected ? selectedColor : normalColor;
        public Color ValueColor(bool selected) => selected ? selectedValueColor : normalValueColor;
        public float ArrowAlpha(bool selected) => selected ? selectedArrowAlpha : normalArrowAlpha;
        public Color FillColor(bool selected) => selected ? selectedFillColor : normalFillColor;
        public Color HandleColor(bool selected) => selected ? selectedHandleColor : normalHandleColor;
    }
}
