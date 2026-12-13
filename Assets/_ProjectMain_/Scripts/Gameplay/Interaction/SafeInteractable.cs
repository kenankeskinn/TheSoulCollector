using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class SafeInteractable : Interactable
    {
        [Header("Safe")]
        [SerializeField] private SafeDialMinigame dial;
        [SerializeField] private DialogueData openedDialogue;
        [SerializeField] private UnityEvent onOpened;

        private bool _opened;
        private bool _savedOpened;
        private PlayerInteractor _interactor;

        public override bool CanInteract(PlayerInteractor interactor) => !_opened && !dial.IsRunning;

        public override void Capture()
        {
            _savedOpened = _opened;
        }

        public override void Restore()
        {
            _opened = _savedOpened;
        }

        public override void Interact(PlayerInteractor interactor)
        {
            _interactor = interactor;
            dial.Finished += OnDialFinished;
            dial.Begin();
        }

        private void OnDialFinished(bool success)
        {
            dial.Finished -= OnDialFinished;

            if (!success)
            {
                return;
            }

            _opened = true;
            onOpened.Invoke();
            _interactor.StartDialogue(openedDialogue, transform);
        }
    }
}
