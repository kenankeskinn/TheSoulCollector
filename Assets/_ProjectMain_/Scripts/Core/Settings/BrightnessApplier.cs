using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TheSoulCollector.Core
{
    public class BrightnessApplier : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float maxExposureOffset = 1f;

        [Header("References")]
        [SerializeField] private Volume[] volumes;

        private ColorAdjustments[] _adjustments;
        private float[] _baseExposures;

        private void Awake()
        {
            GameSettings.Load();
            _adjustments = new ColorAdjustments[volumes.Length];
            _baseExposures = new float[volumes.Length];
            for (int i = 0; i < volumes.Length; i++)
            {
                if (!volumes[i].profile.TryGet(out _adjustments[i]))
                {
                    GameLogger.Error($"{name}: {volumes[i].name} has no Color Adjustments override.", this);
                    enabled = false;
                    return;
                }

                _baseExposures[i] = _adjustments[i].postExposure.value;
            }
        }

        private void OnEnable()
        {
            GameSettings.Changed += Apply;
            Apply();
        }

        private void OnDisable()
        {
            GameSettings.Changed -= Apply;
        }

        private void Apply()
        {
            float half = GameSettings.MaxPercent * 0.5f;
            float offset = (GameSettings.Brightness - half) / half * maxExposureOffset;
            for (int i = 0; i < _adjustments.Length; i++)
            {
                _adjustments[i].postExposure.overrideState = true;
                _adjustments[i].postExposure.value = _baseExposures[i] + offset;
            }
        }
    }
}
