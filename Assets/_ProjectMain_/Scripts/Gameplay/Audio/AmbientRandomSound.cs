using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class AmbientRandomSound : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Vector2 intervalRange = new Vector2(25f, 50f);
        [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f);

        [Header("References")]
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip clip;

        private float timer;

        private void OnEnable()
        {
            timer = Random.Range(intervalRange.x, intervalRange.y);
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = Random.Range(intervalRange.x, intervalRange.y);
            source.pitch = Random.Range(pitchRange.x, pitchRange.y);
            source.PlayOneShot(clip);
        }
    }
}
