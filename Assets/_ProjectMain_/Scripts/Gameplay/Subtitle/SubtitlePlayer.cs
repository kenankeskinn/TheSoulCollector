using System;
using TheSoulCollector.UI;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class SubtitlePlayer : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private float charactersPerSecond = 15f;
        [SerializeField] private float minLineDuration = 1.5f;

        [Header("References")]
        [SerializeField] private SubtitleUI ui;
        [SerializeField] private AudioSource voiceSource;

        private SubtitleData data;
        private int lineIndex;
        private float remaining;

        public bool IsPlaying => data != null;
        public event Action<SubtitleData> Finished;

        private void Awake()
        {
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Capture()
        {
        }

        public void Restore()
        {
            Stop();
        }

        private void Update()
        {
            if (data == null || Time.timeScale == 0f)
            {
                return;
            }

            remaining -= Time.unscaledDeltaTime;

            if (remaining <= 0f)
            {
                NextLine();
            }
        }

        public void Play(SubtitleData subtitle)
        {
            if (subtitle.Lines.Length == 0)
            {
                return;
            }

            data = subtitle;
            lineIndex = 0;
            ShowLine();
        }

        public void Stop()
        {
            if (data == null)
            {
                return;
            }

            data = null;
            voiceSource.Stop();
            ui.Hide();
        }

        private void NextLine()
        {
            lineIndex++;

            if (lineIndex >= data.Lines.Length)
            {
                SubtitleData finished = data;
                Stop();
                Finished?.Invoke(finished);
                return;
            }

            ShowLine();
        }

        private void ShowLine()
        {
            SubtitleData.Line line = data.Lines[lineIndex];
            remaining = line.duration > 0f ? line.duration : Mathf.Max(minLineDuration, line.text.Length / charactersPerSecond);
            voiceSource.Stop();

            if (line.voice != null)
            {
                voiceSource.clip = line.voice;
                voiceSource.Play();
                remaining = Mathf.Max(remaining, line.voice.length);
            }

            ui.Show(line.speaker, line.text);
        }
    }
}
