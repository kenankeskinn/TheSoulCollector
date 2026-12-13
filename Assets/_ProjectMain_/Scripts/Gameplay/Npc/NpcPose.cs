using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class NpcPose : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private string defaultState = "Locomotion";
        [SerializeField] private float blendDuration = 0.35f;

        [Header("References")]
        [SerializeField] private Animator animator;

        private string current;
        private string saved;

        private void Awake()
        {
            current = defaultState;
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Capture()
        {
            saved = current;
        }

        public void Restore()
        {
            if (saved != current)
            {
                Play(saved);
            }
        }

        public void Play(string state)
        {
            current = state;
            animator.CrossFadeInFixedTime(state, blendDuration);
        }
    }
}
