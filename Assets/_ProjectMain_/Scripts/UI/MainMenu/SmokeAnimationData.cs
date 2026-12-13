using System;
using UnityEngine;

namespace TheSoulCollector.UI
{
    [Serializable]
    public class SmokeAnimationData
    {
        [SerializeField] private float segmentDuration;
        [SerializeField] private SmokeLayerData[] layers;

        public float SegmentDuration => segmentDuration;
        public SmokeLayerData[] Layers => layers;
    }
}
