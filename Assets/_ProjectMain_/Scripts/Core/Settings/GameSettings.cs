using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Core
{
    [AutoStaticsCleanup]
    public static partial class GameSettings
    {
        public const int MaxPercent = 100;

        private const string BrightnessKey = "Settings.Brightness";
        private const string SubtitlesKey = "Settings.Subtitles";
        private const int DefaultBrightness = 50;

        private static bool _isLoaded;

        public static event Action Changed;

        public static int Brightness { get; private set; } = DefaultBrightness;
        public static bool Subtitles { get; private set; } = true;

        public static void Load()
        {
            if (_isLoaded)
            {
                return;
            }

            _isLoaded = true;
            Brightness = PlayerPrefs.GetInt(BrightnessKey, DefaultBrightness);
            Subtitles = PlayerPrefs.GetInt(SubtitlesKey, 1) == 1;
            DisplaySettings.Load();
            SoundSettings.Load();
            DisplaySettings.Apply();
        }

        public static void StepBrightness(int delta)
        {
            Brightness = Mathf.Clamp(Brightness + delta, 0, MaxPercent);
            PlayerPrefs.SetInt(BrightnessKey, Brightness);
            Commit();
        }

        public static void ToggleSubtitles()
        {
            Subtitles = !Subtitles;
            PlayerPrefs.SetInt(SubtitlesKey, Subtitles ? 1 : 0);
            Commit();
        }

        public static int Wrap(int value, int count)
        {
            return (value % count + count) % count;
        }

        internal static void Commit()
        {
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
