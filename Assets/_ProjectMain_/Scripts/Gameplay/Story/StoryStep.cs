using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class StoryStep : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private bool once = true;
        [SerializeField] private bool saveCheckpoint = true;

        [Header("Story")]
        [SerializeField] private QuestData requiredQuest;
        [SerializeField] private QuestData nextQuest;
        [SerializeField] private bool clearQuest;
        [SerializeField] private SubtitleData subtitle;
        [SerializeField] private UnityEvent onFired;

        [Header("References")]
        [SerializeField] private QuestTracker questTracker;
        [SerializeField] private CheckpointManager checkpointManager;
        [SerializeField] private SubtitlePlayer subtitlePlayer;

        private bool fired;
        private bool savedFired;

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
            savedFired = fired;
        }

        public void Restore()
        {
            fired = savedFired;
        }

        public void Fire()
        {
            if ((fired && once) || (requiredQuest != null && questTracker.Current != requiredQuest))
            {
                return;
            }

            fired = true;

            if (subtitle != null)
            {
                subtitlePlayer.Play(subtitle);
            }

            if (nextQuest != null)
            {
                questTracker.SetQuest(nextQuest);
            }
            else if (clearQuest)
            {
                questTracker.ClearQuest();
            }

            onFired.Invoke();

            if (saveCheckpoint)
            {
                checkpointManager.Save();
            }
        }
    }
}
