using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.Core
{
    public class GameplayPauser : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputActionAsset gameplayActions;

        private readonly List<InputAction> _suspendedActions = new List<InputAction>();
        private CursorLockMode _savedLockMode;
        private bool _savedCursorVisible;
        private float _savedTimeScale = 1f;

        public bool IsPaused { get; private set; }

        public void Pause(InputAction keepEnabled)
        {
            foreach (InputAction action in gameplayActions)
            {
                if (action.enabled && action != keepEnabled)
                {
                    _suspendedActions.Add(action);
                    action.Disable();
                }
            }

            _savedTimeScale = Time.timeScale;
            _savedLockMode = Cursor.lockState;
            _savedCursorVisible = Cursor.visible;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            IsPaused = true;
        }

        public void Resume()
        {
            Time.timeScale = _savedTimeScale;
            AudioListener.pause = false;
            Cursor.lockState = _savedLockMode;
            Cursor.visible = _savedCursorVisible;
            IsPaused = false;

            for (int i = 0; i < _suspendedActions.Count; i++)
            {
                _suspendedActions[i].Enable();
            }

            _suspendedActions.Clear();
        }
    }
}
