using UnityEngine;

namespace TheSoulCollector.Core
{
    public class SoundVolumeSource : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private SoundChannel channel;
        [SerializeField] private bool playDuringPause;

        [Header("References")]
        [SerializeField] private AudioSource source;

        private float _baseVolume;

        private void Awake()
        {
            GameSettings.Load();
            _baseVolume = source.volume;
            source.ignoreListenerPause = playDuringPause;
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
            source.volume = _baseVolume * SoundSettings.Volume(channel);
        }
    }
}
