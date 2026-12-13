using TheSoulCollector.Core;
using TheSoulCollector.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TheSoulCollector.UI
{
    public class PauseMenuController : MenuController
    {
        [Header("Settings")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField, Range(0f, 1f)] private float navigateThreshold = 0.5f;
        [SerializeField] private string resumeDescription = "Kaldığın yerden oynamaya devam et.";
        [SerializeField] private string settingsDescription = "Görüntü, ses ve altyazı ayarlarını değiştir.";
        [SerializeField] private string mainMenuDescription = "Ana menüye dön. Kaydedilmemiş ilerlemen kaybolur.";
        [SerializeField] private string quitDescription = "Oyunu tamamen kapat.";

        [Header("Input")]
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private InputActionReference navigateAction;
        [SerializeField] private InputActionReference submitAction;

        [Header("Screens")]
        [SerializeField] private GameObject root;
        [SerializeField] private MenuScreen mainScreen;
        [SerializeField] private MenuScreen settingsScreen;
        [SerializeField] private MenuScreen displayScreen;
        [SerializeField] private MenuScreen soundScreen;
        [SerializeField] private GameObject settingsBackdrop;
        [SerializeField] private SettingsMenuPresenter settingsPresenter;
        [SerializeField] private TMP_Text description;

        [Header("References")]
        [SerializeField] private GameplayPauser pauser;
        [SerializeField] private SafeDialMinigame safeDial;

        private MenuScreen _activeScreen;

        private void OnEnable()
        {
            pauseAction.action.performed += OnPausePerformed;
            navigateAction.action.performed += OnNavigatePerformed;
            submitAction.action.performed += OnSubmitPerformed;
            mainScreen.SelectionChanged += OnMainSelectionChanged;
            pauseAction.action.Enable();
        }

        private void OnDisable()
        {
            pauseAction.action.performed -= OnPausePerformed;
            navigateAction.action.performed -= OnNavigatePerformed;
            submitAction.action.performed -= OnSubmitPerformed;
            mainScreen.SelectionChanged -= OnMainSelectionChanged;

            if (pauser.IsPaused)
            {
                Resume();
            }

            pauseAction.action.Disable();
        }

        public override void Submit(MenuRowAction action)
        {
            switch (action)
            {
                case MenuRowAction.Resume:
                    Resume();
                    break;
                case MenuRowAction.OpenSettings:
                    ShowScreen(settingsScreen, true);
                    break;
                case MenuRowAction.OpenDisplay:
                    ShowScreen(displayScreen, true);
                    break;
                case MenuRowAction.OpenSound:
                    ShowScreen(soundScreen, true);
                    break;
                case MenuRowAction.ReturnToMainMenu:
                    Resume();
                    SceneManager.LoadScene(mainMenuScene);
                    break;
                case MenuRowAction.Quit:
                    Application.Quit();
                    break;
                default:
                    Step(action, 1);
                    break;
            }
        }

        public override void Step(MenuRowAction action, int direction)
        {
            settingsPresenter.Step(action, direction);
        }

        public override void Back()
        {
            if (_activeScreen == displayScreen || _activeScreen == soundScreen)
            {
                ShowScreen(settingsScreen, false);
                return;
            }

            if (_activeScreen == settingsScreen)
            {
                ShowScreen(mainScreen, false);
                return;
            }

            Resume();
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            if (safeDial != null && safeDial.IsRunning)
            {
                safeDial.Cancel();
                return;
            }

            if (pauser.IsPaused)
            {
                Back();
                return;
            }

            Pause();
        }

        private void OnNavigatePerformed(InputAction.CallbackContext context)
        {
            Vector2 direction = context.ReadValue<Vector2>();

            if (Mathf.Abs(direction.y) > navigateThreshold)
            {
                _activeScreen.Move(direction.y > 0f ? -1 : 1);
            }
            else if (Mathf.Abs(direction.x) > navigateThreshold)
            {
                _activeScreen.StepSelected(direction.x > 0f ? 1 : -1);
            }
        }

        private void OnSubmitPerformed(InputAction.CallbackContext context)
        {
            _activeScreen.SubmitSelected();
        }

        private void OnMainSelectionChanged(MenuRow row)
        {
            description.text = DescriptionFor(row.Action);
        }

        private string DescriptionFor(MenuRowAction action)
        {
            switch (action)
            {
                case MenuRowAction.Resume:
                    return resumeDescription;
                case MenuRowAction.OpenSettings:
                    return settingsDescription;
                case MenuRowAction.ReturnToMainMenu:
                    return mainMenuDescription;
                default:
                    return quitDescription;
            }
        }

        private void Pause()
        {
            pauser.Pause(pauseAction.action);
            navigateAction.action.Enable();
            submitAction.action.Enable();
            root.SetActive(true);
            ShowScreen(mainScreen, true);
        }

        private void Resume()
        {
            _activeScreen.Close();
            _activeScreen = null;
            root.SetActive(false);
            navigateAction.action.Disable();
            submitAction.action.Disable();
            pauser.Resume();
        }

        private void ShowScreen(MenuScreen screen, bool resetSelection)
        {
            if (_activeScreen != null)
            {
                _activeScreen.Close();
            }

            _activeScreen = screen;
            settingsBackdrop.SetActive(screen != mainScreen);
            description.gameObject.SetActive(screen == mainScreen);
            screen.Open(resetSelection);
        }
    }
}
