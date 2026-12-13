using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class InteractionPromptUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text label;

        private string current;

        public void Show(string prompt)
        {
            if (current != prompt)
            {
                current = prompt;
                label.text = "[F] " + prompt;
            }

            panel.SetActive(true);
        }

        public void Hide()
        {
            panel.SetActive(false);
        }
    }
}
