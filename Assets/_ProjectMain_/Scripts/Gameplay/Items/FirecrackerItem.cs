using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class FirecrackerItem : ThrowableItem
    {
        [Header("Firecracker")]
        [SerializeField] private float fuseTime = 2f;
        [SerializeField] private float explosionNoiseRadius = 15f;
        [SerializeField] private float flashIntensity = 40f;
        [SerializeField] private float flashDuration = 0.6f;
        [SerializeField] private float cleanupDelay = 1.5f;

        [Header("Effects")]
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private ParticleSystem burst;
        [SerializeField] private Light flash;

        private float fuseRemaining;
        private float explodedTime;
        private bool lit;
        private bool exploded;
        private float savedFuseRemaining;
        private bool savedLit;
        private bool savedExploded;

        public bool HasExploded => exploded;

        public override void Capture()
        {
            base.Capture();
            savedFuseRemaining = fuseRemaining;
            savedLit = lit;
            savedExploded = exploded;
        }

        public override void Restore()
        {
            base.Restore();
            fuseRemaining = savedFuseRemaining;
            lit = savedLit;
            exploded = savedExploded;
            flash.enabled = exploded;
            burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            if (lit)
            {
                sparks.Play();
            }
            else
            {
                sparks.Stop();
            }
        }

        private void Update()
        {
            if (lit)
            {
                fuseRemaining -= Time.deltaTime;

                if (fuseRemaining <= 0f)
                {
                    Explode();
                }

                return;
            }

            if (!exploded)
            {
                return;
            }

            float elapsed = Time.time - explodedTime;
            flash.intensity = flashIntensity * Mathf.Clamp01(1f - elapsed / flashDuration);

            if (elapsed >= cleanupDelay)
            {
                gameObject.SetActive(false);
            }
        }

        protected override void OnThrown()
        {
            lit = true;
            fuseRemaining = fuseTime;
            sparks.Play();
        }

        protected override void OnLanded(Collision collision, bool hard)
        {
        }

        private void Explode()
        {
            lit = false;
            exploded = true;
            explodedTime = Time.time;
            sparks.Stop();
            burst.Play();
            flash.enabled = true;
            flash.intensity = flashIntensity;
            SetVisible(false);
            ItemCollider.enabled = false;
            Body.isKinematic = true;
            Noise.Emit(transform.position, explosionNoiseRadius);
        }
    }
}
