using System.Diagnostics;
using UnityEngine;

namespace TheSoulCollector.Core
{
    public static class GameLogger
    {
        [Conditional("UNITY_EDITOR"), Conditional("DEBUG")]
        public static void Log(string message, Object context = null) => UnityEngine.Debug.Log(message, context);

        [Conditional("UNITY_EDITOR"), Conditional("DEBUG")]
        public static void Warning(string message, Object context = null) => UnityEngine.Debug.LogWarning(message, context);

        public static void Error(string message, Object context = null) => UnityEngine.Debug.LogError(message, context);
    }
}
