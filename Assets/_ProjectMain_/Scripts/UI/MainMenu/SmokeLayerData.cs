using System;
using UnityEngine;

namespace TheSoulCollector.UI
{
    [Serializable]
    public class SmokeLayerData
    {
        [SerializeField] private string name;
        [SerializeField] private float baseWidth;
        [SerializeField] private float baseHeight;
        [SerializeField] private SmokeKeyframe[] keys;

        public string Name => name;
        public float BaseWidth => baseWidth;
        public float BaseHeight => baseHeight;
        public SmokeKeyframe[] Keys => keys;
    }
}
