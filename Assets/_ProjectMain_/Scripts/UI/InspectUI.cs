using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class InspectUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text body;

        public bool IsOpen { get; private set; }

        public void Show(string text)
        {
            body.text = text;
            panel.SetActive(true);
            IsOpen = true;
        }

        public void Hide()
        {
            panel.SetActive(false);
            IsOpen = false;
        }
    }
}
