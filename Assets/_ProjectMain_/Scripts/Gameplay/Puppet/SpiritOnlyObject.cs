using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [AutoStaticsCleanup]
    public partial class SpiritOnlyObject : MonoBehaviour
    {
        public static readonly List<SpiritOnlyObject> Active = new List<SpiritOnlyObject>();

        [Header("References")]
        [SerializeField] private Renderer[] renderers;

        private void OnEnable()
        {
            Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        public void SetVisible(bool visible)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = visible;
            }
        }
    }
}
