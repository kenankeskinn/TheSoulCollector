using System;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [CreateAssetMenu(menuName = "The Soul Collector/Dialogue", fileName = "Dialogue")]
    public class DialogueData : ScriptableObject
    {
        [Serializable]
        public struct Line
        {
            public string speaker;
            [TextArea(2, 5)] public string text;
        }

        [Header("Lines")]
        [SerializeField] private Line[] lines;

        [Header("Auto Advance")]
        [SerializeField] private bool autoAdvance;
        [SerializeField] private float autoAdvanceDelay = 2f;

        public Line[] Lines => lines;
        public bool AutoAdvance => autoAdvance;
        public float AutoAdvanceDelay => autoAdvanceDelay;
    }
}
