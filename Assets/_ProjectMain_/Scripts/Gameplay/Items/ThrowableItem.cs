using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class ThrowableItem : MonoBehaviour, ICheckpointState
    {
        private struct Snapshot
        {
            public Transform parent;
            public Vector3 position;
            public Quaternion rotation;
            public bool active;
            public bool kinematic;
            public bool colliderEnabled;
            public bool pickupEnabled;
            public bool visible;
            public bool flying;
        }

        [Header("Item")]
        [SerializeField] private string displayName = "Taş";
        [SerializeField] private Sprite icon;

        [Header("Impact")]
        [SerializeField] private float minImpactSpeed = 3f;

        [Header("References")]
        [SerializeField] private Rigidbody body;
        [SerializeField] private Collider itemCollider;
        [SerializeField] private PickupInteractable pickup;
        [SerializeField] private Renderer[] renderers;

        private Vector3 pendingVelocity;
        private bool hasPendingVelocity;
        private bool flying;
        private Collider ignoredCollider;
        private Snapshot saved;

        public string DisplayName => displayName;
        public Sprite Icon => icon;

        protected Rigidbody Body => body;
        protected Collider ItemCollider => itemCollider;

        private void Awake()
        {
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        private void FixedUpdate()
        {
            if (!hasPendingVelocity)
            {
                return;
            }

            body.linearVelocity = pendingVelocity;
            body.angularVelocity = Random.insideUnitSphere * 8f;
            hasPendingVelocity = false;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!flying)
            {
                return;
            }

            flying = false;

            if (ignoredCollider != null)
            {
                Physics.IgnoreCollision(itemCollider, ignoredCollider, false);
                ignoredCollider = null;
            }

            OnLanded(collision, collision.relativeVelocity.magnitude >= minImpactSpeed);
        }

        public void PickUp(Transform hand)
        {
            pickup.enabled = false;
            itemCollider.enabled = false;
            body.isKinematic = true;
            transform.SetParent(hand, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            SetVisible(false);
        }

        public void Drop(Vector3 position)
        {
            transform.SetParent(null);
            transform.position = position;
            itemCollider.enabled = true;
            body.isKinematic = false;
            SetVisible(true);
            pickup.enabled = true;
        }

        public void Throw(Vector3 velocity, Collider ignore)
        {
            transform.SetParent(null);
            itemCollider.enabled = true;
            ignoredCollider = ignore;
            Physics.IgnoreCollision(itemCollider, ignore, true);
            body.isKinematic = false;
            pendingVelocity = velocity;
            hasPendingVelocity = true;
            flying = true;
            SetVisible(true);
            OnThrown();
        }

        public virtual void Capture()
        {
            saved.parent = transform.parent;
            saved.position = transform.localPosition;
            saved.rotation = transform.localRotation;
            saved.active = gameObject.activeSelf;
            saved.kinematic = body.isKinematic;
            saved.colliderEnabled = itemCollider.enabled;
            saved.pickupEnabled = pickup.enabled;
            saved.visible = renderers[0].enabled;
            saved.flying = flying;
        }

        public virtual void Restore()
        {
            if (ignoredCollider != null)
            {
                Physics.IgnoreCollision(itemCollider, ignoredCollider, false);
                ignoredCollider = null;
            }

            hasPendingVelocity = false;
            flying = saved.flying;
            gameObject.SetActive(saved.active);
            transform.SetParent(saved.parent, false);
            transform.SetLocalPositionAndRotation(saved.position, saved.rotation);
            body.position = transform.position;
            body.rotation = transform.rotation;
            itemCollider.enabled = saved.colliderEnabled;
            body.isKinematic = saved.kinematic;

            if (!saved.kinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            pickup.enabled = saved.pickupEnabled;
            SetVisible(saved.visible);
        }

        protected virtual void OnThrown()
        {
        }

        protected virtual void OnLanded(Collision collision, bool hard)
        {
            pickup.enabled = true;

            if (!hard)
            {
                return;
            }

            ImpactTarget target = collision.collider.GetComponentInParent<ImpactTarget>();

            if (target != null)
            {
                target.Hit();
            }
        }

        protected void SetVisible(bool visible)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = visible;
            }
        }
    }
}
