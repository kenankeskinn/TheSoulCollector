using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [AutoStaticsCleanup]
    public partial class NpcName : MonoBehaviour
    {
        public static readonly List<NpcName> Active = new List<NpcName>();

        [Header("Settings")]
        [SerializeField] private string displayName;

        [Header("References")]
        [SerializeField] private Transform labelPoint;
        [SerializeField] private Renderer body;

        public string DisplayName => displayName;
        public Transform LabelPoint => labelPoint;
        public bool IsVisible => body.enabled && body.gameObject.activeInHierarchy;

        private void OnEnable()
        {
            if (displayName.Length > 0)
            {
                Active.Add(this);
            }
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }
    }
}
