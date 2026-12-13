using System;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class QuestTracker : MonoBehaviour, ICheckpointState
    {
        private QuestData saved;

        public QuestData Current { get; private set; }
        public event Action Changed;

        private void Awake()
        {
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void SetQuest(QuestData quest)
        {
            if (quest == Current)
            {
                return;
            }

            Current = quest;
            Changed?.Invoke();
        }

        public void ClearQuest()
        {
            SetQuest(null);
        }

        public void Capture()
        {
            saved = Current;
        }

        public void Restore()
        {
            SetQuest(saved);
        }
    }
}
