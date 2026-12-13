using System;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class QuestSoulBonds : MonoBehaviour, ICheckpointState
    {
        [Serializable]
        private struct Entry
        {
            public QuestData quest;
            public int node;
        }

        [Header("Chapter")]
        [SerializeField] private Entry[] entries;

        [Header("References")]
        [SerializeField] private SoulBondChain chain;
        [SerializeField] private QuestTracker tracker;

        private int baseNode = -1;
        private int offset;
        private QuestData savedQuest;
        private int savedOffset;

        private void Awake()
        {
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        private void OnEnable()
        {
            tracker.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            tracker.Changed -= Refresh;
        }

        public void Capture()
        {
            savedQuest = tracker.Current;
            savedOffset = offset;
        }

        public void Restore()
        {
            offset = savedOffset;
            Apply();
        }

        public void Advance()
        {
            offset++;
            Apply();
        }

        private void Refresh()
        {
            baseNode = -1;
            QuestData current = tracker.Current;

            for (int i = 0; i < entries.Length; i++)
            {
                if (current != null && entries[i].quest == current)
                {
                    baseNode = entries[i].node;
                    break;
                }
            }

            offset = current != null && current == savedQuest ? savedOffset : 0;
            Apply();
        }

        private void Apply()
        {
            if (baseNode < 0)
            {
                chain.gameObject.SetActive(false);
                return;
            }

            chain.SetStartNode(baseNode + offset);
            chain.gameObject.SetActive(true);
        }
    }
}
