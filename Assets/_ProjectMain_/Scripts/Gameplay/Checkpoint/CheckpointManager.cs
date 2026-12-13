using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [AutoStaticsCleanup]
    public partial class CheckpointManager : MonoBehaviour
    {
        private static readonly List<ICheckpointState> States = new List<ICheckpointState>();

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;

        public static void Register(ICheckpointState state)
        {
            States.Add(state);
            state.Capture();
        }

        public static void Unregister(ICheckpointState state)
        {
            States.Remove(state);
        }

        private void Start()
        {
            Save();
        }

        public void Save()
        {
            for (int i = 0; i < States.Count; i++)
            {
                States[i].Capture();
            }
        }

        public void Restore()
        {
            playerPuppet.Release();

            for (int i = 0; i < States.Count; i++)
            {
                States[i].Restore();
            }
        }
    }
}
