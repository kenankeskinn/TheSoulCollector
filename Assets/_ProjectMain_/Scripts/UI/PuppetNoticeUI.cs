using TheSoulCollector.Gameplay;
using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class PuppetNoticeUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private string rejectedText = "İradesi çok güçlü";
        [SerializeField] private float duration = 2.5f;

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text label;

        private float remaining;

        private void OnEnable()
        {
            playerPuppet.Rejected += OnRejected;
        }

        private void OnDisable()
        {
            playerPuppet.Rejected -= OnRejected;
        }

        private void Update()
        {
            if (remaining <= 0f)
            {
                return;
            }

            remaining -= Time.unscaledDeltaTime;

            if (remaining <= 0f)
            {
                panel.SetActive(false);
            }
        }

        private void OnRejected(PuppetTarget target)
        {
            label.text = rejectedText;
            remaining = duration;
            panel.SetActive(true);
        }
    }
}
