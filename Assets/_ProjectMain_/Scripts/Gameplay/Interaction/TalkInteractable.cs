using System;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class TalkInteractable : Interactable
    {
        [Header("Talk")]
        [SerializeField] private DialogueData dialogue;

        private bool talked;
        private bool savedTalked;
        private DialogueData savedDialogue;

        public event Action<PlayerInteractor> Talked;

        public override bool CanInteract(PlayerInteractor interactor) => !talked;

        public override void Capture()
        {
            savedTalked = talked;
            savedDialogue = dialogue;
        }

        public override void Restore()
        {
            talked = savedTalked;
            dialogue = savedDialogue;
        }

        public override void Interact(PlayerInteractor interactor)
        {
            talked = true;
            Talked?.Invoke(interactor);
            interactor.StartDialogue(dialogue, transform);
        }

        public void SetDialogue(DialogueData newDialogue)
        {
            if (newDialogue == dialogue)
            {
                return;
            }

            dialogue = newDialogue;
            talked = false;
        }
    }
}
