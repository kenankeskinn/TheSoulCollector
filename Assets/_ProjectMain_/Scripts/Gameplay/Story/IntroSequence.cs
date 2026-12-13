using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheSoulCollector.Gameplay
{
    public class IntroSequence : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private string nextScene = "MainGameScene";

        [Header("Story")]
        [SerializeField] private DialogueData introDialogue;

        [Header("References")]
        [SerializeField] private DialogueRunner runner;

        private void OnEnable()
        {
            runner.Finished += OnDialogueFinished;
        }

        private void OnDisable()
        {
            runner.Finished -= OnDialogueFinished;
        }

        private void Start()
        {
            runner.Play(introDialogue);
        }

        private void OnDialogueFinished(DialogueData dialogue)
        {
            if (dialogue == introDialogue)
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }
}
