using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class NpcAnimation : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");

        [Header("Settings")]
        [SerializeField] private float dampTime = 0.12f;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform body;

        private Vector3 lastPosition;

        private void OnEnable()
        {
            lastPosition = body.position;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            if (deltaTime <= 0f)
            {
                return;
            }

            Vector3 position = body.position;
            Vector3 offset = position - lastPosition;
            offset.y = 0f;
            lastPosition = position;
            animator.SetFloat(SpeedId, offset.magnitude / deltaTime, dampTime, deltaTime);
        }
    }
}
