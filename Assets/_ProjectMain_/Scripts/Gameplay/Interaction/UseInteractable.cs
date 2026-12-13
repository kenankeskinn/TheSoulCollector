using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class UseInteractable : Interactable
    {
        [Header("Use")]
        [SerializeField] private UnityEvent onUse;

        public override void Interact(PlayerInteractor interactor)
        {
            onUse.Invoke();
        }
    }
}
