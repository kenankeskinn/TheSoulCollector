using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class PickupInteractable : Interactable
    {
        [Header("Pickup")]
        [SerializeField] private ThrowableItem item;

        public override bool CanInteract(PlayerInteractor interactor) => !interactor.Inventory.IsFull;

        public override void Interact(PlayerInteractor interactor)
        {
            interactor.Inventory.Add(item);
        }
    }
}
