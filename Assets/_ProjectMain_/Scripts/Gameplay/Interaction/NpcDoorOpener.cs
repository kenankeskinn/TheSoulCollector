using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class NpcDoorOpener : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private float radius = 2.5f;
        [SerializeField] private float maxHeightDifference = 1.5f;
        [SerializeField] private bool openForPuppet;

        [Header("References")]
        [SerializeField] private DoorToggle[] doors;
        [SerializeField] private Transform[] npcs;
        [SerializeField] private PlayerPuppet playerPuppet;

        private bool opened;
        private bool savedOpened;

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
            savedOpened = opened;
        }

        public void Restore()
        {
            opened = savedOpened;
        }

        private void Update()
        {
            bool near = IsAnyoneNear();

            if (near && !opened)
            {
                if (doors[0].IsOpen)
                {
                    return;
                }

                opened = true;

                for (int i = 0; i < doors.Length; i++)
                {
                    doors[i].Open();
                }
            }
            else if (!near && opened)
            {
                opened = false;

                for (int i = 0; i < doors.Length; i++)
                {
                    doors[i].Close();
                }
            }
        }

        private bool IsAnyoneNear()
        {
            PuppetTarget puppet = playerPuppet.Current;
            Transform puppetTransform = puppet != null ? puppet.transform : null;

            if (openForPuppet && puppetTransform != null && IsNear(puppetTransform.position))
            {
                return true;
            }

            for (int i = 0; i < npcs.Length; i++)
            {
                Transform npc = npcs[i];

                if (npc == puppetTransform || !npc.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (IsNear(npc.position))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsNear(Vector3 position)
        {
            Vector3 offset = position - transform.position;

            if (Mathf.Abs(offset.y) > maxHeightDifference)
            {
                return false;
            }

            offset.y = 0f;
            return offset.sqrMagnitude <= radius * radius;
        }
    }
}
