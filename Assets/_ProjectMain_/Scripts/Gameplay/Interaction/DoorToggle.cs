using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class DoorToggle : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private Vector3 closedEuler;
        [SerializeField] private Vector3 openEuler = new Vector3(0f, 90f, 0f);
        [SerializeField] private float speed = 6f;

        [Header("References")]
        [SerializeField] private Transform door;

        [Header("Sound")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip closeClip;

        private Quaternion target;
        private bool moving;
        private bool savedOpen;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            target = Quaternion.Euler(closedEuler);
            door.localRotation = target;
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Capture()
        {
            savedOpen = IsOpen;
        }

        public void Restore()
        {
            IsOpen = savedOpen;
            target = Quaternion.Euler(IsOpen ? openEuler : closedEuler);
            door.localRotation = target;
            moving = false;
        }

        private void Update()
        {
            if (!moving)
            {
                return;
            }

            door.localRotation = Quaternion.Slerp(door.localRotation, target, speed * Time.deltaTime);

            if (Quaternion.Angle(door.localRotation, target) < 0.5f)
            {
                door.localRotation = target;
                moving = false;
            }
        }

        public void Toggle()
        {
            SetOpen(!IsOpen);
        }

        public void Open()
        {
            if (!IsOpen)
            {
                SetOpen(true);
            }
        }

        public void Close()
        {
            if (IsOpen)
            {
                SetOpen(false);
            }
        }

        private void SetOpen(bool value)
        {
            IsOpen = value;
            target = Quaternion.Euler(IsOpen ? openEuler : closedEuler);
            moving = true;

            AudioClip clip = IsOpen ? openClip : closeClip;

            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
