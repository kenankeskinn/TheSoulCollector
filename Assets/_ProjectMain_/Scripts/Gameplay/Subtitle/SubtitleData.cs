using System;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [CreateAssetMenu(menuName = "The Soul Collector/Subtitle", fileName = "Subtitle")]
    public class SubtitleData : ScriptableObject
    {
        [Serializable]
        public struct Line
        {
            public string speaker;
            [TextArea(2, 4)] public string text;
            [Min(0f)] public float duration;
            public AudioClip voice;
        }

        [Header("Lines")]
        [SerializeField] private Line[] lines;

        public Line[] Lines => lines;
    }
}
