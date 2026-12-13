using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class InspectInteractable : Interactable
    {
        [Header("Inspect")]
        [SerializeField, TextArea(3, 6)] private string text;

        public override void Interact(PlayerInteractor interactor)
        {
            interactor.ShowInspect(text);
        }
    }
}
