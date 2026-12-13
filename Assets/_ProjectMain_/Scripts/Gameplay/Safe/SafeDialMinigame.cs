using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace TheSoulCollector.Gameplay
{
    public class SafeDialMinigame : MonoBehaviour, ICheckpointState
    {
        private const int NumberCount = 100;
        private const float DegreesPerNumber = 360f / NumberCount;

        [Header("Settings")]
        [SerializeField] private int combinationLength = 3;
        [SerializeField] private float rotateSensitivity = 0.25f;
        [SerializeField] private int tolerance = 1;
        [SerializeField] private int feelRange = 4;
        [SerializeField] private int minNumberGap = 15;

        [Header("References")]
        [SerializeField] private InputActionReference rotateAction;
        [SerializeField] private InputActionReference confirmAction;
        [SerializeField] private Behaviour cameraInput;

        private int[] _combination;

        public event Action<bool> RunningChanged;
        public event Action<bool> Finished;
        public event Action<bool> Attempted;

        public bool IsRunning { get; private set; }
        public float DialAngle { get; private set; }
        public int CurrentNumber { get; private set; }
        public float Proximity { get; private set; }
        public int Unlocked { get; private set; }
        public int CombinationLength => combinationLength;

        private void Awake()
        {
            _combination = new int[combinationLength];
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        private void OnEnable()
        {
            confirmAction.action.performed += OnConfirmPerformed;
        }

        private void OnDisable()
        {
            confirmAction.action.performed -= OnConfirmPerformed;
            SetInputEnabled(false);
        }

        public void Capture()
        {
        }

        public void Restore()
        {
            if (IsRunning)
            {
                End(false);
            }
        }

        public void Begin()
        {
            if (IsRunning)
            {
                return;
            }

            DialAngle = 0f;
            Unlocked = 0;
            GenerateCombination();
            UpdateDial();
            IsRunning = true;
            SetInputEnabled(true);
            RunningChanged?.Invoke(true);
        }

        private void Update()
        {
            if (!IsRunning)
            {
                return;
            }

            DialAngle += rotateAction.action.ReadValue<Vector2>().x * rotateSensitivity;
            UpdateDial();
        }

        private void UpdateDial()
        {
            CurrentNumber = Mathf.RoundToInt(Mathf.Repeat(-DialAngle, 360f) / DegreesPerNumber) % NumberCount;
            int distance = Distance(CurrentNumber, _combination[Unlocked % combinationLength]);
            Proximity = Mathf.Clamp01(1f - (float)distance / (feelRange + 1));
        }

        private void OnConfirmPerformed(InputAction.CallbackContext context)
        {
            if (!IsRunning)
            {
                return;
            }

            bool hit = Distance(CurrentNumber, _combination[Unlocked]) <= tolerance;
            Unlocked = hit ? Unlocked + 1 : 0;
            Attempted?.Invoke(hit);

            if (Unlocked >= combinationLength)
            {
                End(true);
                return;
            }

            UpdateDial();
        }

        public void Cancel()
        {
            if (IsRunning)
            {
                End(false);
            }
        }

        private void GenerateCombination()
        {
            for (int i = 0; i < combinationLength; i++)
            {
                int number;

                do
                {
                    number = Random.Range(0, NumberCount);
                }
                while (IsTooClose(number, i));

                _combination[i] = number;
            }
        }

        private bool IsTooClose(int number, int index)
        {
            int previous = index == 0 ? 0 : _combination[index - 1];
            return Distance(number, previous) < minNumberGap;
        }

        private static int Distance(int a, int b)
        {
            int difference = Mathf.Abs(a - b) % NumberCount;
            return Mathf.Min(difference, NumberCount - difference);
        }

        private void End(bool success)
        {
            IsRunning = false;
            SetInputEnabled(false);
            RunningChanged?.Invoke(false);
            Finished?.Invoke(success);
        }

        private void SetInputEnabled(bool value)
        {
            if (cameraInput != null)
            {
                cameraInput.enabled = !value;
            }

            if (value)
            {
                rotateAction.action.Enable();
                confirmAction.action.Enable();
                return;
            }

            rotateAction.action.Disable();
            confirmAction.action.Disable();
        }
    }
}
