using TheSoulCollector.Core;
using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class SubtitleUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Color speakerColor = new Color(0.6f, 0.85f, 1f);
        [SerializeField] private float fadeDuration = 0.25f;

        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text label;

        private string speakerColorHex;
        private float targetAlpha;

        private void Awake()
        {
            GameSettings.Load();
            speakerColorHex = ColorUtility.ToHtmlStringRGB(speakerColor);
            canvasGroup.alpha = 0f;
            panel.SetActive(false);
        }

        private void Update()
        {
            float alpha = canvasGroup.alpha;

            if (alpha == targetAlpha)
            {
                return;
            }

            alpha = Mathf.MoveTowards(alpha, targetAlpha, Time.unscaledDeltaTime / fadeDuration);
            canvasGroup.alpha = alpha;

            if (alpha <= 0f)
            {
                panel.SetActive(false);
            }
        }

        public void Show(string speaker, string text)
        {
            if (!GameSettings.Subtitles)
            {
                return;
            }

            label.text = string.IsNullOrEmpty(speaker) ? text : $"<color=#{speakerColorHex}>{speaker}:</color> {text}";
            panel.SetActive(true);
            targetAlpha = 1f;
        }

        public void Hide()
        {
            targetAlpha = 0f;
        }
    }
}
