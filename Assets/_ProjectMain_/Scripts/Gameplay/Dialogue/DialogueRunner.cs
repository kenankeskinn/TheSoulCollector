using System;
using TheSoulCollector.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.Gameplay
{
    public class DialogueRunner : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private float charactersPerSecond = 40f;

        [Header("References")]
        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private DialogueUI ui;

        private DialogueData data;
        private int lineIndex;
        private float visibleCharacters;
        private int lineLength;
        private float autoAdvanceTimer;

        public bool IsRunning { get; private set; }
        public event Action<bool> RunningChanged;
        public event Action<DialogueData> Finished;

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
            if (IsRunning)
            {
                Stop();
            }
        }

        private void OnEnable()
        {
            advanceAction.action.performed += OnAdvancePerformed;
            advanceAction.action.Enable();
        }

        private void OnDisable()
        {
            advanceAction.action.performed -= OnAdvancePerformed;
            advanceAction.action.Disable();
        }

        private void Update()
        {
            if (!IsRunning)
            {
                return;
            }

            if (visibleCharacters < lineLength)
            {
                visibleCharacters = Mathf.Min(visibleCharacters + charactersPerSecond * Time.deltaTime, lineLength);
                ui.SetVisibleCharacters(Mathf.FloorToInt(visibleCharacters), visibleCharacters >= lineLength && !data.AutoAdvance);
                return;
            }

            if (!data.AutoAdvance)
            {
                return;
            }

            autoAdvanceTimer -= Time.deltaTime;

            if (autoAdvanceTimer <= 0f)
            {
                NextLine();
            }
        }

        public void Play(DialogueData dialogue)
        {
            if (IsRunning || dialogue.Lines.Length == 0)
            {
                return;
            }

            data = dialogue;
            lineIndex = 0;
            IsRunning = true;
            ui.SetActive(true);
            ShowLine();
            RunningChanged?.Invoke(true);
        }

        public void Advance()
        {
            if (!IsRunning)
            {
                return;
            }

            if (visibleCharacters < lineLength)
            {
                visibleCharacters = lineLength;
                ui.SetVisibleCharacters(lineLength, !data.AutoAdvance);
                return;
            }

            NextLine();
        }

        private void OnAdvancePerformed(InputAction.CallbackContext context)
        {
            Advance();
        }

        private void NextLine()
        {
            lineIndex++;

            if (lineIndex >= data.Lines.Length)
            {
                DialogueData finished = data;
                Stop();
                Finished?.Invoke(finished);
                return;
            }

            ShowLine();
        }

        private void ShowLine()
        {
            DialogueData.Line line = data.Lines[lineIndex];
            lineLength = line.text.Length;
            visibleCharacters = 0f;
            autoAdvanceTimer = data.AutoAdvanceDelay;
            ui.SetLine(line.speaker, line.text);
            ui.SetVisibleCharacters(0, false);
        }

        private void Stop()
        {
            IsRunning = false;
            data = null;
            ui.SetActive(false);
            RunningChanged?.Invoke(false);
        }
    }
}
