using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class SubtitleTrigger : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private bool once = true;

        [Header("References")]
        [SerializeField] private SubtitleData subtitle;
        [SerializeField] private SubtitlePlayer player;

        private bool played;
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

        private void OnTriggerEnter(Collider other)
        {
            if ((played && once) || !other.CompareTag("Player"))
            {
                return;
            }

            played = true;
            player.Play(subtitle);
        }
    }
}
