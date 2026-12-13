using System;
using UnityEngine;

namespace TheSoulCollector.UI
{
    [Serializable]
    public struct SmokeKeyframe
    {
        [SerializeField] private float x;
        [SerializeField] private float y;
        [SerializeField] private float angle;
        [SerializeField] private float width;
        [SerializeField] private float height;
        [SerializeField] private float alpha;

        public float X => x;
        public float Y => y;
        public float Angle => angle;
        public float Width => width;
        public float Height => height;
        public float Alpha => alpha;
    }
}
