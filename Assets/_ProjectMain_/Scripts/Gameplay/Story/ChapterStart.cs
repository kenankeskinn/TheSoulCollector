using TheSoulCollector.UI;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class ChapterStart : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float fadeInDuration = 2.5f;
        [SerializeField] private float questDelay = 1.5f;

        [Header("Story")]
        [SerializeField] private QuestData firstQuest;

        [Header("References")]
        [SerializeField] private QuestTracker questTracker;
        [SerializeField] private CheckpointManager checkpointManager;
        [SerializeField] private ScreenFadeUI screenFade;

        private void Start()
        {
            screenFade.SetAlpha(1f);
            screenFade.FadeTo(0f, fadeInDuration);
            Invoke(nameof(GiveFirstQuest), questDelay);
        }

        private void GiveFirstQuest()
        {
            questTracker.SetQuest(firstQuest);
            checkpointManager.Save();
        }
    }
}
