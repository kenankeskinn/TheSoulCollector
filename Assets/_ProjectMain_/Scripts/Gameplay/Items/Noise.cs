using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [AutoStaticsCleanup]
    public static partial class Noise
    {
        public static event Action<Vector3, float> Emitted;

        public static void Emit(Vector3 position, float radius)
        {
            Emitted?.Invoke(position, radius);
        }
    }
}
