using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [CreateAssetMenu(menuName = "The Soul Collector/Quest", fileName = "Quest")]
    public class QuestData : ScriptableObject
    {
        [Header("Quest")]
        [SerializeField] private string title;
        [SerializeField, TextArea(2, 4)] private string description;

        public string Title => title;
        public string Description => description;
    }
}
