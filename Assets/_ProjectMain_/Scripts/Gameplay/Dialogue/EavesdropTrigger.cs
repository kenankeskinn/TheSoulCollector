using UnityEngine;
using UnityEngine.Playables;

namespace TheSoulCollector.Gameplay
{
    public class EavesdropTrigger : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private bool once = true;

        [Header("References")]
        [SerializeField] private DialogueData dialogue;
        [SerializeField] private DialogueRunner runner;
        [SerializeField] private PlayableDirector cinematic;
        [SerializeField] private PlayerPuppet playerPuppet;

        private bool played;
        private bool showing;
        private bool savedPlayed;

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
            savedPlayed = played;
        }

        public void Restore()
        {
            played = savedPlayed;
        }

        private void OnDisable()
        {
            if (showing)
            {
                EndCinematic();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (played && once)
            {
                return;
            }

            if (!other.CompareTag("Player") || playerPuppet.Current != null || playerPuppet.IsCasting)
            {
                return;
            }

            played = true;
            bool wasRunning = runner.IsRunning;
            runner.Play(dialogue);

            if (!wasRunning && runner.IsRunning)
            {
                BeginCinematic();
            }
        }

        private void BeginCinematic()
        {
            showing = true;
            runner.RunningChanged += OnRunningChanged;
            cinematic.Play();
        }

        private void EndCinematic()
        {
            showing = false;
            runner.RunningChanged -= OnRunningChanged;
            cinematic.Stop();
        }

        private void OnRunningChanged(bool running)
        {
            if (!running)
            {
                EndCinematic();
            }
        }
    }
}
