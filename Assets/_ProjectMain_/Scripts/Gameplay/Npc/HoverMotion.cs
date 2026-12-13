using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class HoverMotion : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float amplitude = 0.08f;
        [SerializeField] private float frequency = 0.4f;

        private Vector3 restPosition;

        private void Awake()
        {
            restPosition = transform.localPosition;
        }

        private void Update()
        {
            float offset = Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * amplitude;
            transform.localPosition = restPosition + Vector3.up * offset;
        }
    }
}
