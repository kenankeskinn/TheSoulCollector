using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class DialogueUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int charactersPerTypeSound = 4;

        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text speakerLabel;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject continueHint;

        [Header("Sound")]
        [SerializeField] private AudioSource typeSource;
        [SerializeField] private AudioClip typeClip;

        private int visibleCharacters;

        public void SetActive(bool value)
        {
            panel.SetActive(value);
        }

        public void SetLine(string speaker, string text)
        {
            speakerLabel.text = speaker;
            body.text = text;
            visibleCharacters = 0;
        }

        public void SetVisibleCharacters(int count, bool showContinueHint)
        {
            if (count / charactersPerTypeSound > visibleCharacters / charactersPerTypeSound)
            {
                typeSource.PlayOneShot(typeClip);
            }

            visibleCharacters = count;
            body.maxVisibleCharacters = count;
            continueHint.SetActive(showContinueHint);
        }
    }
}
