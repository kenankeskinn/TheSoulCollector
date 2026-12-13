using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class TriggerEvent : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool allowPuppet;
        [SerializeField] private UnityEvent onEntered;

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;

        private void OnTriggerEnter(Collider other)
        {
            PuppetTarget body = playerPuppet.Current;
            bool spirit = body == null && other.CompareTag("Player");
            bool puppet = allowPuppet && body != null && other.transform == body.transform;

            if (!spirit && !puppet)
            {
                return;
            }

            onEntered.Invoke();
        }
    }
}
