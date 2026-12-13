using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class QuestSoulBonds : MonoBehaviour
    {
        [Header("Chapter")]
        [SerializeField] private QuestData[] quests;

        [Header("References")]
        [SerializeField] private SoulBondChain chain;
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
            int index = System.Array.IndexOf(quests, tracker.Current);

            if (tracker.Current == null || index < 0)
            {
                chain.gameObject.SetActive(false);
                return;
            }

            chain.SetStartNode(index);
            chain.gameObject.SetActive(true);
        }
    }
}
