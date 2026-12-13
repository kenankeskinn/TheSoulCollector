using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class StoryInteractable : Interactable
    {
        [Header("Requirements")]
        [SerializeField] private ThrowableItem requiredItem;
        [SerializeField] private PuppetTarget requiredBody;
        [SerializeField] private DoorToggle requiredClosedDoor;
        [SerializeField] private bool consumeItem;
        [SerializeField] private bool once = true;

        [Header("Events")]
        [SerializeField] private UnityEvent onUse;

        private bool used;
        private bool savedUsed;

        public override bool CanInteract(PlayerInteractor interactor)
        {
            if (used && once)
            {
                return false;
            }

            if (requiredBody != null && interactor.Puppet.Current != requiredBody)
            {
                return false;
            }

            if (requiredClosedDoor != null && requiredClosedDoor.IsOpen)
            {
                return false;
            }

            return requiredItem == null || interactor.Inventory.Selected == requiredItem;
        }

        public override void Capture()
        {
            savedUsed = used;
        }

        public override void Restore()
        {
            used = savedUsed;
        }

        public override void Interact(PlayerInteractor interactor)
        {
            used = true;

            if (consumeItem && requiredItem != null)
            {
                interactor.Inventory.TakeSelected().gameObject.SetActive(false);
            }

            onUse.Invoke();
        }
    }
}
