using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class DelayedEvent : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private float delay = 5f;
        [SerializeField] private UnityEvent onElapsed;

        private float timer;
        private bool running;
        private float savedTimer;
        private bool savedRunning;

        private void Awake()
        {
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Capture()
        {
            savedTimer = timer;
            savedRunning = running;
        }

        public void Restore()
        {
            timer = savedTimer;
            running = savedRunning;
        }

        private void Update()
        {
            if (!running)
            {
                return;
            }

            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                running = false;
                onElapsed.Invoke();
            }
        }

        public void Fire()
        {
            timer = delay;
            running = true;
        }
    }
}
