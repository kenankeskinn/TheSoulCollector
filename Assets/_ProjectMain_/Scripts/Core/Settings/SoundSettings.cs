using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Core
{
    [AutoStaticsCleanup]
    public static partial class SoundSettings
    {
        private const string EffectsVolumeKey = "Settings.EffectsVolume";
        private const string MusicVolumeKey = "Settings.MusicVolume";

        public static int EffectsVolume { get; private set; } = GameSettings.MaxPercent;
        public static int MusicVolume { get; private set; } = GameSettings.MaxPercent;

        internal static void Load()
        {
            EffectsVolume = PlayerPrefs.GetInt(EffectsVolumeKey, GameSettings.MaxPercent);
            MusicVolume = PlayerPrefs.GetInt(MusicVolumeKey, GameSettings.MaxPercent);
        }

        public static float Volume(SoundChannel channel)
        {
            int percent = channel == SoundChannel.Music ? MusicVolume : EffectsVolume;
            return percent / (float)GameSettings.MaxPercent;
        }

        public static void StepEffectsVolume(int delta)
        {
            EffectsVolume = Mathf.Clamp(EffectsVolume + delta, 0, GameSettings.MaxPercent);
            PlayerPrefs.SetInt(EffectsVolumeKey, EffectsVolume);
            GameSettings.Commit();
        }

        public static void StepMusicVolume(int delta)
        {
            MusicVolume = Mathf.Clamp(MusicVolume + delta, 0, GameSettings.MaxPercent);
            PlayerPrefs.SetInt(MusicVolumeKey, MusicVolume);
            GameSettings.Commit();
        }
    }
}
