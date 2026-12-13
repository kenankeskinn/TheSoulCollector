using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class ImpactTarget : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private bool breakOnce = true;

        [Header("References")]
        [SerializeField] private GameObject intactVisual;
        [SerializeField] private GameObject brokenVisual;

        [Header("Events")]
        [SerializeField] private UnityEvent onHit;

        private bool savedBroken;

        public bool IsBroken { get; private set; }

        private void Awake()
        {
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Hit()
        {
            if (IsBroken && breakOnce)
            {
                return;
            }

            IsBroken = true;
            RefreshVisuals();
            onHit.Invoke();
        }

        public void Capture()
        {
            savedBroken = IsBroken;
        }

        public void Restore()
        {
            if (IsBroken == savedBroken)
            {
                return;
            }

            IsBroken = savedBroken;
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            if (intactVisual != null)
            {
                intactVisual.SetActive(!IsBroken);
            }

            if (brokenVisual != null)
            {
                brokenVisual.SetActive(IsBroken);
            }
        }
    }
}
