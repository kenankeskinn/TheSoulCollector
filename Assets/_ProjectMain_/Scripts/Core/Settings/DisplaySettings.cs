using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Core
{
    [AutoStaticsCleanup]
    public static partial class DisplaySettings
    {
        private const string DisplayModeKey = "Settings.DisplayMode";
        private const string ResolutionWidthKey = "Settings.ResolutionWidth";
        private const string ResolutionHeightKey = "Settings.ResolutionHeight";
        private const string VSyncKey = "Settings.VSync";

        private static readonly List<Vector2Int> _resolutions = new List<Vector2Int>();

        public static DisplayModeOption Mode { get; private set; }
        public static int ResolutionIndex { get; private set; }
        public static bool VSync { get; private set; } = true;
        public static Vector2Int CurrentResolution => _resolutions[ResolutionIndex];

        internal static void Load()
        {
            CollectResolutions();
            Mode = (DisplayModeOption)PlayerPrefs.GetInt(DisplayModeKey, (int)DisplayModeOption.FullScreen);
            VSync = PlayerPrefs.GetInt(VSyncKey, 1) == 1;
            Resolution native = Screen.currentResolution;
            int width = PlayerPrefs.GetInt(ResolutionWidthKey, native.width);
            int height = PlayerPrefs.GetInt(ResolutionHeightKey, native.height);
            int index = _resolutions.IndexOf(new Vector2Int(width, height));
            ResolutionIndex = index >= 0 ? index : _resolutions.Count - 1;
        }

        internal static void Apply()
        {
            Screen.SetResolution(CurrentResolution.x, CurrentResolution.y, ToFullScreenMode(Mode));
            QualitySettings.vSyncCount = VSync ? 1 : 0;
        }

        public static void StepMode(int delta)
        {
            int count = Enum.GetValues(typeof(DisplayModeOption)).Length;
            Mode = (DisplayModeOption)GameSettings.Wrap((int)Mode + delta, count);
            PlayerPrefs.SetInt(DisplayModeKey, (int)Mode);
            Apply();
            GameSettings.Commit();
        }

        public static void StepResolution(int delta)
        {
            ResolutionIndex = GameSettings.Wrap(ResolutionIndex + delta, _resolutions.Count);
            PlayerPrefs.SetInt(ResolutionWidthKey, CurrentResolution.x);
            PlayerPrefs.SetInt(ResolutionHeightKey, CurrentResolution.y);
            Apply();
            GameSettings.Commit();
        }

        public static void ToggleVSync()
        {
            VSync = !VSync;
            PlayerPrefs.SetInt(VSyncKey, VSync ? 1 : 0);
            Apply();
            GameSettings.Commit();
        }

        private static void CollectResolutions()
        {
            _resolutions.Clear();
            foreach (Resolution resolution in Screen.resolutions)
            {
                Vector2Int size = new Vector2Int(resolution.width, resolution.height);
                if (!_resolutions.Contains(size))
                {
                    _resolutions.Add(size);
                }
            }

            if (_resolutions.Count == 0)
            {
                _resolutions.Add(new Vector2Int(Screen.width, Screen.height));
            }
        }

        private static FullScreenMode ToFullScreenMode(DisplayModeOption mode)
        {
            switch (mode)
            {
                case DisplayModeOption.Borderless:
                    return FullScreenMode.FullScreenWindow;
                case DisplayModeOption.Windowed:
                    return FullScreenMode.Windowed;
                default:
                    return FullScreenMode.ExclusiveFullScreen;
            }
        }
    }
}
