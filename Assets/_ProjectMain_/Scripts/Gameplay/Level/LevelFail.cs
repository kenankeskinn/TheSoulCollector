using TheSoulCollector.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.Gameplay
{
    public class LevelFail : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float fadeDuration = 2.5f;

        [Header("References")]
        [SerializeField] private InputActionReference retryAction;
        [SerializeField] private CheckpointManager checkpointManager;
        [SerializeField] private LevelFailUI ui;
        [SerializeField] private Behaviour[] playerControls;

        private float fade;

        public bool IsFailed { get; private set; }

        private void OnEnable()
        {
            retryAction.action.performed += OnRetryPerformed;
            retryAction.action.Enable();
        }

        private void OnDisable()
        {
            retryAction.action.performed -= OnRetryPerformed;
            retryAction.action.Disable();
        }

        private void Update()
        {
            if (!IsFailed || fade >= 1f)
            {
                return;
            }

            fade = Mathf.Min(1f, fade + Time.unscaledDeltaTime / fadeDuration);
            ui.SetFade(fade);

            if (fade >= 1f)
            {
                ui.ShowContent();
            }
        }

        public void Fail(string reason)
        {
            if (IsFailed)
            {
                return;
            }

            IsFailed = true;
            fade = 0f;
            SetControlsEnabled(false);
            Time.timeScale = 0f;
            ui.Show(reason);
        }

        private void OnRetryPerformed(InputAction.CallbackContext context)
        {
            if (!IsFailed || fade < 1f)
            {
                return;
            }

            IsFailed = false;
            Time.timeScale = 1f;
            SetControlsEnabled(true);
            checkpointManager.Restore();
            ui.Hide();
        }

        private void SetControlsEnabled(bool value)
        {
            for (int i = 0; i < playerControls.Length; i++)
            {
                playerControls[i].enabled = value;
            }
        }
    }
}
