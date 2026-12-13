using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public enum InteractionMode
    {
        Spirit,
        Puppet
    }

    [AutoStaticsCleanup]
    public abstract partial class Interactable : MonoBehaviour, ICheckpointState
    {
        public static readonly List<Interactable> Active = new List<Interactable>();

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Header("Settings")]
        [SerializeField] private string prompt = "İncele";
        [SerializeField] private InteractionMode mode = InteractionMode.Spirit;

        [Header("Highlight")]
        [SerializeField] private Renderer[] highlightRenderers;
        [SerializeField, ColorUsage(false, true)] private Color glowColor = new Color(1.4f, 1.8f, 2.2f);
        [SerializeField] private float pulseSpeed = 3f;
        [SerializeField] private float fadeSpeed = 6f;

        private MaterialPropertyBlock block;
        private Color[] baseColors;
        private float amount;
        private float target;

        public string Prompt => prompt;
        public InteractionMode Mode => mode;
        public virtual bool CanInteract(PlayerInteractor interactor) => true;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            baseColors = new Color[highlightRenderers.Length];

            for (int i = 0; i < highlightRenderers.Length; i++)
            {
                baseColors[i] = highlightRenderers[i].sharedMaterial.GetColor(BaseColorId);
            }

            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        public virtual void Capture()
        {
        }

        public virtual void Restore()
        {
        }

        private void OnEnable()
        {
            Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
            amount = 0f;
            target = 0f;
            ApplyGlow(0f);
        }

        private void Update()
        {
            if (amount <= 0f && target <= 0f)
            {
                return;
            }

            amount = Mathf.MoveTowards(amount, target, fadeSpeed * Time.deltaTime);
            float pulse = amount * (0.6f + 0.4f * Mathf.Sin(Time.time * pulseSpeed));
            ApplyGlow(pulse);
        }

        public void SetHighlighted(bool value)
        {
            target = value ? 1f : 0f;
        }

        public abstract void Interact(PlayerInteractor interactor);

        private void ApplyGlow(float pulse)
        {
            for (int i = 0; i < highlightRenderers.Length; i++)
            {
                Renderer renderer = highlightRenderers[i];

                if (renderer == null)
                {
                    continue;
                }

                renderer.GetPropertyBlock(block);
                block.SetColor(BaseColorId, Color.Lerp(baseColors[i], glowColor, pulse));
                renderer.SetPropertyBlock(block);
            }
        }
    }
}
