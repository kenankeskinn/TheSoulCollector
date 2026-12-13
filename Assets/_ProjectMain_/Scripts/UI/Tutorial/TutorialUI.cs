using TheSoulCollector.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.UI
{
    public class TutorialUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float startDelay = 2.5f;

        [Header("Pages")]
        [SerializeField] private TutorialPage[] startPages;
        [SerializeField] private TutorialPage[] puppetPages;

        [Header("References")]
        [SerializeField] private InputActionReference continueAction;
        [SerializeField] private GameplayPauser pauser;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text bodyLabel;

        private TutorialPage[] pages;
        private int pageIndex;
        private bool puppetShown;

        private void OnEnable()
        {
            continueAction.action.performed += OnContinuePerformed;
        }

        private void OnDisable()
        {
            continueAction.action.performed -= OnContinuePerformed;

            if (pages != null)
            {
                Close();
            }
        }

        private void Start()
        {
            panel.SetActive(false);
            Invoke(nameof(ShowStart), startDelay);
        }

        public void ShowPuppet()
        {
            if (puppetShown)
            {
                return;
            }

            puppetShown = true;
            Open(puppetPages);
        }

        private void ShowStart()
        {
            Open(startPages);
        }

        private void Open(TutorialPage[] newPages)
        {
            if (pages != null || newPages.Length == 0)
            {
                return;
            }

            pages = newPages;
            pageIndex = 0;
            pauser.Pause(null);
            continueAction.action.Enable();
            panel.SetActive(true);
            ShowPage();
        }

        private void OnContinuePerformed(InputAction.CallbackContext context)
        {
            if (pages == null)
            {
                return;
            }

            pageIndex++;

            if (pageIndex < pages.Length)
            {
                ShowPage();
                return;
            }

            Close();
        }

        private void ShowPage()
        {
            titleLabel.text = pages[pageIndex].Title;
            bodyLabel.text = pages[pageIndex].Body;
        }

        private void Close()
        {
            pages = null;
            panel.SetActive(false);
            continueAction.action.Disable();
            pauser.Resume();
        }
    }
}
