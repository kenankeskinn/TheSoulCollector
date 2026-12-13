using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class SoulAudio : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float spiritSoundInterval = 20f;

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private SoulSight soulSight;
        [SerializeField] private AudioSource source;

        [Header("Clips")]
        [SerializeField] private AudioClip possessClip;
        [SerializeField] private AudioClip releaseClip;
        [SerializeField] private AudioClip soulSightOnClip;
        [SerializeField] private AudioClip soulSightOffClip;
        [SerializeField] private AudioClip spiritClip;

        private bool possessing;
        private float spiritTimer;

        private void OnEnable()
        {
            playerPuppet.PossessionChanged += OnPossessionChanged;
            soulSight.Changed += OnSoulSightChanged;
            possessing = playerPuppet.Current != null;
            spiritTimer = spiritSoundInterval;
        }

        private void OnDisable()
        {
            playerPuppet.PossessionChanged -= OnPossessionChanged;
            soulSight.Changed -= OnSoulSightChanged;
        }

        private void Update()
        {
            if (possessing)
            {
                return;
            }

            spiritTimer -= Time.deltaTime;
            if (spiritTimer <= 0f)
            {
                spiritTimer = spiritSoundInterval;
                source.PlayOneShot(spiritClip);
            }
        }

        private void OnPossessionChanged()
        {
            bool nowPossessing = playerPuppet.Current != null;
            if (nowPossessing == possessing)
            {
                return;
            }

            possessing = nowPossessing;
            spiritTimer = spiritSoundInterval;
            source.PlayOneShot(possessing ? possessClip : releaseClip);
        }

        private void OnSoulSightChanged(bool active)
        {
            source.PlayOneShot(active ? soulSightOnClip : soulSightOffClip);
        }
    }
}
