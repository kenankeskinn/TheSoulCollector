using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class CheckpointActive : MonoBehaviour, ICheckpointState
    {
        [Header("References")]
        [SerializeField] private GameObject[] targets;

        private bool[] saved;

        private void Awake()
        {
            saved = new bool[targets.Length];
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Capture()
        {
            for (int i = 0; i < targets.Length; i++)
            {
                saved[i] = targets[i].activeSelf;
            }
        }

        public void Restore()
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].SetActive(saved[i]);
            }
        }
    }
}
