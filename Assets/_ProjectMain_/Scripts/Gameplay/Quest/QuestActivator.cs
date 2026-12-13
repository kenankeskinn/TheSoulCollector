using System;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class QuestActivator : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public QuestData quest;
            public GameObject[] targets;
        }

        [Header("Entries")]
        [SerializeField] private Entry[] entries;

        [Header("References")]
        [SerializeField] private QuestTracker tracker;

        private void OnEnable()
        {
            tracker.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            tracker.Changed -= Refresh;
        }

        private void Refresh()
        {
            QuestData current = tracker.Current;

            for (int i = 0; i < entries.Length; i++)
            {
                bool active = entries[i].quest == current;
                GameObject[] targets = entries[i].targets;

                for (int j = 0; j < targets.Length; j++)
                {
                    targets[j].SetActive(active);
                }
            }
        }
    }
}
