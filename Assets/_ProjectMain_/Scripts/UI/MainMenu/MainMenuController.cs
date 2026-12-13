using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TheSoulCollector.UI
{
    public class MainMenuController : MenuController
    {
        [Header("Settings")]
        [SerializeField] private string gameSceneName = "MainGameScene";
        [SerializeField, Range(0f, 1f)] private float navigateThreshold = 0.5f;

        [Header("Input")]
        [SerializeField] private InputActionReference navigateAction;
        [SerializeField] private InputActionReference submitAction;
        [SerializeField] private InputActionReference backAction;

        [Header("Screens")]
        [SerializeField] private MenuScreen mainScreen;
        [SerializeField] private MenuScreen settingsScreen;
        [SerializeField] private MenuScreen displayScreen;
        [SerializeField] private MenuScreen soundScreen;
        [SerializeField] private GameObject creditsScreen;
        [SerializeField] private GameObject settingsBackdrop;
        [SerializeField] private SettingsMenuPresenter settingsPresenter;

        private MenuScreen _activeScreen;
        private bool _isLoadingGame;

        private void OnEnable()
        {
            navigateAction.action.performed += OnNavigatePerformed;
            submitAction.action.performed += OnSubmitPerformed;
            backAction.action.performed += OnBackPerformed;
            navigateAction.action.Enable();
            submitAction.action.Enable();
            backAction.action.Enable();
        }

        private void OnDisable()
        {
            navigateAction.action.performed -= OnNavigatePerformed;
            submitAction.action.performed -= OnSubmitPerformed;
            backAction.action.performed -= OnBackPerformed;
            navigateAction.action.Disable();
            submitAction.action.Disable();
            backAction.action.Disable();
        }

        private void Start()
        {
            settingsScreen.Close();
            displayScreen.Close();
            soundScreen.Close();
            creditsScreen.SetActive(false);
            ShowScreen(mainScreen, true);
        }

        public override void Submit(MenuRowAction action)
        {
            switch (action)
            {
                case MenuRowAction.StartGame:
                    StartGame();
                    break;
                case MenuRowAction.OpenSettings:
                    ShowScreen(settingsScreen, true);
                    break;
                case MenuRowAction.OpenCredits:
                    ShowCredits();
                    break;
                case MenuRowAction.Quit:
                    Quit();
                    break;
                case MenuRowAction.OpenDisplay:
                    ShowScreen(displayScreen, true);
                    break;
                case MenuRowAction.OpenSound:
                    ShowScreen(soundScreen, true);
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
            if (creditsScreen.activeSelf)
            {
                creditsScreen.SetActive(false);
                ShowScreen(mainScreen, false);
            }
            else if (_activeScreen == displayScreen || _activeScreen == soundScreen)
            {
                ShowScreen(settingsScreen, false);
            }
            else if (_activeScreen == settingsScreen)
            {
                ShowScreen(mainScreen, false);
            }
        }

        private void OnNavigatePerformed(InputAction.CallbackContext context)
        {
            if (_activeScreen == null)
            {
                return;
            }

            Vector2 direction = context.ReadValue<Vector2>();
            if (direction.y > navigateThreshold)
            {
                _activeScreen.Move(-1);
            }
            else if (direction.y < -navigateThreshold)
            {
                _activeScreen.Move(1);
            }
            else if (direction.x > navigateThreshold)
            {
                _activeScreen.StepSelected(1);
            }
            else if (direction.x < -navigateThreshold)
            {
                _activeScreen.StepSelected(-1);
            }
        }

        private void OnSubmitPerformed(InputAction.CallbackContext context)
        {
            if (_activeScreen != null)
            {
                _activeScreen.SubmitSelected();
            }
        }

        private void OnBackPerformed(InputAction.CallbackContext context)
        {
            Back();
        }

        private void ShowScreen(MenuScreen screen, bool resetSelection)
        {
            if (_activeScreen != null)
            {
                _activeScreen.Close();
            }

            _activeScreen = screen;
            settingsBackdrop.SetActive(screen != mainScreen);
            screen.Open(resetSelection);
        }

        private void ShowCredits()
        {
            _activeScreen.Close();
            _activeScreen = null;
            settingsBackdrop.SetActive(false);
            creditsScreen.SetActive(true);
        }

        private void StartGame()
        {
            if (_isLoadingGame)
            {
                return;
            }

            _isLoadingGame = true;
            SceneManager.LoadScene(gameSceneName);
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

    }
}
