using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class NpcTalkAnimation : MonoBehaviour
    {
        private static readonly int TalkingId = Animator.StringToHash("Talking");

        [Header("Settings")]
        [SerializeField] private float turnSpeed = 3f;

        [Header("References")]
        [SerializeField] private TalkInteractable talk;
        [SerializeField] private Animator animator;
        [SerializeField] private DialogueRunner runner;

        private Transform listener;

        private void OnEnable()
        {
            talk.Talked += OnTalked;
            runner.RunningChanged += OnRunningChanged;
        }

        private void OnDisable()
        {
            talk.Talked -= OnTalked;
            runner.RunningChanged -= OnRunningChanged;
        }

        private void Update()
        {
            if (listener == null)
            {
                return;
            }

            Vector3 direction = listener.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }

        private void OnTalked(PlayerInteractor interactor)
        {
            listener = interactor.transform;
            animator.SetBool(TalkingId, true);
        }

        private void OnRunningChanged(bool running)
        {
            if (running || listener == null)
            {
                return;
            }

            listener = null;
            animator.SetBool(TalkingId, false);
        }
    }
}
