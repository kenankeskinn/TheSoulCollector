using System;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class PlayerInventory : MonoBehaviour, ICheckpointState
    {
        [Header("Settings")]
        [SerializeField] private float dropDistance = 0.7f;
        [SerializeField] private float dropHeight = 0.5f;

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;

        [Header("Sound")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip pickupClip;

        private ThrowableItem item;
        private ThrowableItem savedItem;
        private PuppetTarget body;

        public event Action Changed;

        public ThrowableItem Selected => item;
        public bool IsFull => item != null;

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
            savedItem = item;
        }

        public void Restore()
        {
            item = savedItem;
            Changed?.Invoke();
        }

        private void OnEnable()
        {
            playerPuppet.PossessionChanged += OnPossessionChanged;
        }

        private void OnDisable()
        {
            playerPuppet.PossessionChanged -= OnPossessionChanged;
        }

        public void Add(ThrowableItem newItem)
        {
            if (item != null)
            {
                return;
            }

            item = newItem;
            item.PickUp(body.HandPoint);
            sfxSource.PlayOneShot(pickupClip);
            Changed?.Invoke();
        }

        public ThrowableItem TakeSelected()
        {
            ThrowableItem taken = item;
            item = null;
            Changed?.Invoke();
            return taken;
        }

        private void OnPossessionChanged()
        {
            if (playerPuppet.Current != null)
            {
                body = playerPuppet.Current;
                return;
            }

            Drop();
            body = null;
        }

        private void Drop()
        {
            if (item == null)
            {
                return;
            }

            Transform bodyTransform = body.transform;
            item.Drop(bodyTransform.position + bodyTransform.forward * dropDistance + Vector3.up * dropHeight);
            item = null;
            Changed?.Invoke();
        }
    }
}
