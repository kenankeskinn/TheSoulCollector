using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace TheSoulCollector.Gameplay
{
    public class SoulSight : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField] private float maxDuration = 8f;
        [SerializeField] private float cooldown = 5f;
        [SerializeField] private float slowTimeScale = 0.6f;
        [SerializeField] private float focusStartDistance = 1.5f;
        [SerializeField] private float bondYawFreedom = 20f;
        [SerializeField] private float bondGrowSpeed = 60f;

        [Header("References")]
        [SerializeField] private InputActionReference soulSightAction;
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private DialogueRunner dialogueRunner;
        [SerializeField] private Volume volume;
        [SerializeField] private Renderer spiritRenderer;
        [SerializeField] private CameraFocus cameraFocus;
        [SerializeField] private Transform bondFocusPoint;

        private MaterialPropertyBlock glowBlock;
        private SoulBondChain followedChain;
        private bool focusing;
        private int glowId;
        private float targetWeight;
        private float defaultFixedDeltaTime;
        private float savedCooldown;

        public bool IsActive { get; private set; }
        public float RemainingTime { get; private set; }
        public float CooldownRemaining { get; private set; }
        public float MaxDuration => maxDuration;
        public float Cooldown => cooldown;
        public event Action<bool> Changed;

        private void Awake()
        {
            defaultFixedDeltaTime = Time.fixedDeltaTime;
            glowBlock = new MaterialPropertyBlock();
            glowId = Shader.PropertyToID("_Glow");
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public void Capture()
        {
            savedCooldown = CooldownRemaining;
        }

        public void Restore()
        {
            if (IsActive)
            {
                SetActive(false);
            }

            CooldownRemaining = savedCooldown;
        }

        private void OnEnable()
        {
            soulSightAction.action.performed += OnSoulSightPerformed;
            soulSightAction.action.Enable();
            playerPuppet.PossessionChanged += OnPossessionChanged;
            dialogueRunner.RunningChanged += OnDialogueRunningChanged;
        }

        private void OnDisable()
        {
            soulSightAction.action.performed -= OnSoulSightPerformed;
            soulSightAction.action.Disable();
            playerPuppet.PossessionChanged -= OnPossessionChanged;
            dialogueRunner.RunningChanged -= OnDialogueRunningChanged;
            SetTimeScale(1f);
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
            {
                return;
            }

            float deltaTime = Time.unscaledDeltaTime;

            if (IsActive)
            {
                RemainingTime -= deltaTime;

                if (RemainingTime <= 0f)
                {
                    SetActive(false);
                }
            }
            else if (CooldownRemaining > 0f)
            {
                CooldownRemaining = Mathf.Max(0f, CooldownRemaining - deltaTime);
            }

            if (!Mathf.Approximately(volume.weight, targetWeight))
            {
                volume.weight = Mathf.MoveTowards(volume.weight, targetWeight, deltaTime / fadeDuration);
                ApplyGlow(volume.weight);
            }

            if (followedChain != null)
            {
                FollowBond();
            }
        }

        private void OnSoulSightPerformed(InputAction.CallbackContext context)
        {
            if (playerPuppet.Current != null || dialogueRunner.IsRunning)
            {
                return;
            }

            if (!IsActive && CooldownRemaining > 0f)
            {
                return;
            }

            SetActive(!IsActive);
        }

        private void OnPossessionChanged()
        {
            if (playerPuppet.Current != null && IsActive)
            {
                SetActive(false);
            }
        }

        private void OnDialogueRunningChanged(bool running)
        {
            if (running && IsActive)
            {
                SetActive(false);
            }
        }

        private void SetActive(bool value)
        {
            IsActive = value;
            targetWeight = value ? 1f : 0f;
            SetTimeScale(value ? slowTimeScale : 1f);

            if (value)
            {
                RemainingTime = maxDuration;
            }
            else
            {
                RemainingTime = 0f;
                CooldownRemaining = cooldown;
            }

            for (int i = 0; i < SoulSightObject.Active.Count; i++)
            {
                SoulSightObject.Active[i].SetVisible(value);
            }

            StopFollowingBond();
            float nearestSqrDistance = float.MaxValue;

            for (int i = 0; i < SoulBondChain.Active.Count; i++)
            {
                SoulBondChain chain = SoulBondChain.Active[i];

                if (!value)
                {
                    chain.Hide();
                    continue;
                }

                chain.Show(transform, bondGrowSpeed);
                float sqrDistance = (chain.FirstNodePosition - transform.position).sqrMagnitude;

                if (sqrDistance < nearestSqrDistance)
                {
                    nearestSqrDistance = sqrDistance;
                    followedChain = chain;
                }
            }

            Changed?.Invoke(value);
        }

        private void FollowBond()
        {
            if (!followedChain.IsGrowingFirstLink)
            {
                StopFollowingBond();
                return;
            }

            Vector3 tip = followedChain.GetTipPosition();
            bondFocusPoint.position = tip;

            if (!focusing && (tip - transform.position).sqrMagnitude > focusStartDistance * focusStartDistance)
            {
                cameraFocus.Focus(bondFocusPoint, bondYawFreedom);
                focusing = true;
            }
        }

        private void StopFollowingBond()
        {
            if (focusing)
            {
                cameraFocus.Release();
                focusing = false;
            }

            followedChain = null;
        }

        private void ApplyGlow(float amount)
        {
            spiritRenderer.GetPropertyBlock(glowBlock);
            glowBlock.SetFloat(glowId, amount);
            spiritRenderer.SetPropertyBlock(glowBlock);
        }

        private void SetTimeScale(float scale)
        {
            Time.timeScale = scale;
            Time.fixedDeltaTime = defaultFixedDeltaTime * scale;
        }
    }
}
