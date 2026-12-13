using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class NoiseListener : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private bool turnToNoise = true;
        [SerializeField] private float turnSpeed = 5f;

        [Header("Events")]
        [SerializeField] private UnityEvent onHeard;

        private Quaternion targetRotation;
        private bool turning;

        private void Awake()
        {
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Capture()
        {
        }

        public void Restore()
        {
            turning = false;
        }

        private void OnEnable()
        {
            Noise.Emitted += OnNoise;
        }

        private void OnDisable()
        {
            Noise.Emitted -= OnNoise;
        }

        private void Update()
        {
            if (!turning)
            {
                return;
            }

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

            if (Quaternion.Angle(transform.rotation, targetRotation) < 1f)
            {
                transform.rotation = targetRotation;
                turning = false;
            }
        }

        private void OnNoise(Vector3 position, float radius)
        {
            Vector3 offset = position - transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude > radius * radius)
            {
                return;
            }

            if (turnToNoise && offset.sqrMagnitude > 0.01f)
            {
                targetRotation = Quaternion.LookRotation(offset);
                turning = true;
            }

            onHeard.Invoke();
        }
    }
}
