using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class PossessionEvent : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private PuppetTarget target;
        [SerializeField] private UnityEvent onPossessed;
        [SerializeField] private UnityEvent onRejected;

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;

        private void OnEnable()
        {
            playerPuppet.Possessed += OnPossessed;
            playerPuppet.Rejected += OnRejected;
        }

        private void OnDisable()
        {
            playerPuppet.Possessed -= OnPossessed;
            playerPuppet.Rejected -= OnRejected;
        }

        private void OnPossessed(PuppetTarget possessed)
        {
            if (possessed == target)
            {
                onPossessed.Invoke();
            }
        }

        private void OnRejected(PuppetTarget rejected)
        {
            if (rejected == target)
            {
                onRejected.Invoke();
            }
        }
    }
}
