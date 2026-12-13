using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class SoulChain : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int points = 24;
        [SerializeField] private float sag = 0.35f;

        [Header("Wrap")]
        [SerializeField] private int wrapPoints = 48;
        [SerializeField] private float wrapTurns = 3f;
        [SerializeField] private float wrapLength = 0.35f;
        [SerializeField] private float wrapRadius = 0.16f;

        [Header("References")]
        [SerializeField] private Transform start;
        [SerializeField] private Transform end;
        [SerializeField] private LineRenderer line;

        private Vector3[] buffer;

        private void Awake()
        {
            buffer = new Vector3[points + wrapPoints];
            line.positionCount = buffer.Length;
        }

        private void LateUpdate()
        {
            Vector3 from = start.position;
            Vector3 axis = end.forward;
            Vector3 center = end.position;
            Vector3 u = Vector3.ProjectOnPlane(from - center, axis).normalized;
            Vector3 v = Vector3.Cross(axis, u);
            Vector3 to = center + u * wrapRadius;
            int last = points - 1;

            for (int i = 0; i < points; i++)
            {
                float t = i / (float)last;
                Vector3 point = Vector3.Lerp(from, to, t);
                point.y -= sag * 4f * t * (1f - t);
                buffer[i] = point;
            }

            float sweep = wrapTurns * Mathf.PI * 2f;

            for (int i = 0; i < wrapPoints; i++)
            {
                float t = (i + 1) / (float)wrapPoints;
                float angle = t * sweep;
                buffer[points + i] = center + axis * (t * wrapLength) + (u * Mathf.Cos(angle) + v * Mathf.Sin(angle)) * wrapRadius;
            }

            line.SetPositions(buffer);
        }
    }
}
