using TheSoulCollector.Core;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class SettingsMenuPresenter : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int percentStep = 5;
        [SerializeField] private string[] displayModeLabels = { "Tam Ekran", "Çerçevesiz Pencere", "Pencere" };
        [SerializeField] private string onLabel = "Açık";
        [SerializeField] private string offLabel = "Kapalı";
        [SerializeField] private string resolutionFormat = "{0} × {1}";

        [Header("Value Rows")]
        [SerializeField] private MenuRow brightnessRow;
        [SerializeField] private MenuRow displayModeRow;
        [SerializeField] private MenuRow resolutionRow;
        [SerializeField] private MenuRow vSyncRow;
        [SerializeField] private MenuRow effectsVolumeRow;
        [SerializeField] private MenuRow musicVolumeRow;
        [SerializeField] private MenuRow subtitlesRow;

        private void Awake()
        {
            GameSettings.Load();
        }

        private void OnEnable()
        {
            GameSettings.Changed += RefreshValues;
        }

        private void OnDisable()
        {
            GameSettings.Changed -= RefreshValues;
        }

        private void Start()
        {
            RefreshValues();
        }

        public void Step(MenuRowAction action, int direction)
        {
            switch (action)
            {
                case MenuRowAction.Brightness:
                    GameSettings.StepBrightness(direction * percentStep);
                    break;
                case MenuRowAction.DisplayMode:
                    DisplaySettings.StepMode(direction);
                    break;
                case MenuRowAction.Resolution:
                    DisplaySettings.StepResolution(direction);
                    break;
                case MenuRowAction.VSync:
                    DisplaySettings.ToggleVSync();
                    break;
                case MenuRowAction.EffectsVolume:
                    SoundSettings.StepEffectsVolume(direction * percentStep);
                    break;
                case MenuRowAction.MusicVolume:
                    SoundSettings.StepMusicVolume(direction * percentStep);
                    break;
                case MenuRowAction.Subtitles:
                    GameSettings.ToggleSubtitles();
                    break;
            }
        }

        private void RefreshValues()
        {
            brightnessRow.SetSlider(GameSettings.Brightness, GameSettings.MaxPercent);
            displayModeRow.SetValue(displayModeLabels[(int)DisplaySettings.Mode]);
            Vector2Int resolution = DisplaySettings.CurrentResolution;
            resolutionRow.SetValue(string.Format(resolutionFormat, resolution.x, resolution.y));
            vSyncRow.SetValue(DisplaySettings.VSync ? onLabel : offLabel);
            effectsVolumeRow.SetSlider(SoundSettings.EffectsVolume, GameSettings.MaxPercent);
            musicVolumeRow.SetSlider(SoundSettings.MusicVolume, GameSettings.MaxPercent);
            subtitlesRow.SetValue(GameSettings.Subtitles ? onLabel : offLabel);
        }
    }
}
