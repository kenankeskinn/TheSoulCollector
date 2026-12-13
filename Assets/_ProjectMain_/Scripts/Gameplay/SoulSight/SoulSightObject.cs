using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [AutoStaticsCleanup]
    public partial class SoulSightObject : MonoBehaviour
    {
        public enum Kind
        {
            HiddenTrace,
            Glow
        }

        public static readonly List<SoulSightObject> Active = new List<SoulSightObject>();

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Header("Settings")]
        [SerializeField] private Kind kind = Kind.HiddenTrace;
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField, ColorUsage(false, true)] private Color glowColor = new Color(0.6f, 1.6f, 2.2f);

        [Header("References")]
        [SerializeField] private Renderer[] renderers;

        private MaterialPropertyBlock block;
        private Color[] baseColors;
        private float blend;
        private float targetBlend;
        private bool fading;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            baseColors = new Color[renderers.Length];

            for (int i = 0; i < renderers.Length; i++)
            {
                baseColors[i] = renderers[i].sharedMaterial.GetColor(BaseColorId);
            }

            Apply();
        }

        private void OnEnable()
        {
            Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        private void Update()
        {
            if (!fading)
            {
                return;
            }

            blend = Mathf.MoveTowards(blend, targetBlend, Time.unscaledDeltaTime / fadeDuration);
            Apply();

            if (Mathf.Approximately(blend, targetBlend))
            {
                fading = false;
            }
        }

        public void SetVisible(bool visible)
        {
            targetBlend = visible ? 1f : 0f;
            fading = true;
        }

        private void Apply()
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                renderer.GetPropertyBlock(block);

                if (kind == Kind.HiddenTrace)
                {
                    Color color = baseColors[i];
                    color.a *= blend;
                    block.SetColor(BaseColorId, color);
                    renderer.enabled = blend > 0f;
                }
                else
                {
                    block.SetColor(BaseColorId, Color.Lerp(baseColors[i], glowColor, blend));
                }

                renderer.SetPropertyBlock(block);
            }
        }
    }
}
