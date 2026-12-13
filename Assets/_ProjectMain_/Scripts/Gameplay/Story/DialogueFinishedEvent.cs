using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class DialogueFinishedEvent : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private DialogueData dialogue;
        [SerializeField] private UnityEvent onFinished;

        [Header("References")]
        [SerializeField] private DialogueRunner runner;

        private void OnEnable()
        {
            runner.Finished += OnFinished;
        }

        private void OnDisable()
        {
            runner.Finished -= OnFinished;
        }

        private void OnFinished(DialogueData finished)
        {
            if (finished == dialogue)
            {
                onFinished.Invoke();
            }
        }
    }
}
