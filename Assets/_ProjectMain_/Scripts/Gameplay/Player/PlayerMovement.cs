using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.Gameplay
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float turnSpeed = 12f;

        [Header("Flight")]
        [SerializeField] private float maxHeight = 14f;
        [SerializeField] private float riseSpeed = 4f;
        [SerializeField] private float descendSpeed = 4f;
        [SerializeField] private float driftSpeed = 0.8f;

        [Header("Footsteps")]
        [SerializeField] private float stepInterval = 0.45f;
        [SerializeField] private Vector2 stepPitchRange = new Vector2(0.9f, 1.1f);
        [SerializeField] private AudioSource footstepSource;
        [SerializeField] private AudioClip footstepClip;

        [Header("References")]
        [SerializeField] private InputActionReference walkAction;
        [SerializeField] private InputActionReference flyAction;
        [SerializeField] private InputActionReference descendAction;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private BoxCollider playArea;
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private Animator animator;

        private Bounds areaBounds;
        private float groundHeight;
        private int isMovingHash;
        private int verticalHash;
        private float stepTimer;

        public bool Locked { get; set; }

        private void Awake()
        {
            isMovingHash = Animator.StringToHash("IsMoving");
            verticalHash = Animator.StringToHash("Vertical");
        }

        private void Start()
        {
            areaBounds = playArea.bounds;
            groundHeight = transform.position.y;
        }

        private void OnEnable()
        {
            walkAction.action.Enable();
            flyAction.action.Enable();
            descendAction.action.Enable();
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void OnDisable()
        {
            walkAction.action.Disable();
            flyAction.action.Disable();
            descendAction.action.Disable();
            Cursor.lockState = CursorLockMode.None;
        }

        private void Update()
        {
            bool possessing = playerPuppet.Current != null;

            if (Locked || playerPuppet.IsCasting)
            {
                if (!possessing)
                {
                    animator.SetBool(isMovingHash, false);
                }

                return;
            }

            Vector3 direction = ReadDirection();

            if (possessing)
            {
                playerPuppet.Current.Move(direction);
                UpdateFootsteps(direction.sqrMagnitude >= 0.0001f);
                return;
            }

            bool isMoving = direction.sqrMagnitude >= 0.0001f;
            animator.SetBool(isMovingHash, isMoving);

            if (isMoving)
            {
                Walk(direction);
            }

            Fly();
        }

        private Vector3 ReadDirection()
        {
            Vector2 input = walkAction.action.ReadValue<Vector2>();
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;

            return forward.normalized * input.y + right.normalized * input.x;
        }

        private void UpdateFootsteps(bool walking)
        {
            if (!walking)
            {
                stepTimer = 0f;
                return;
            }

            stepTimer -= Time.deltaTime;

            if (stepTimer > 0f)
            {
                return;
            }

            stepTimer = stepInterval;
            footstepSource.pitch = Random.Range(stepPitchRange.x, stepPitchRange.y);
            footstepSource.PlayOneShot(footstepClip);
        }

        private void Walk(Vector3 direction)
        {
            float deltaTime = Time.unscaledDeltaTime;
            Vector3 position = transform.position + direction * (moveSpeed * deltaTime);
            position.x = Mathf.Clamp(position.x, areaBounds.min.x, areaBounds.max.x);
            position.z = Mathf.Clamp(position.z, areaBounds.min.z, areaBounds.max.z);

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Quaternion rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * deltaTime);
            transform.SetPositionAndRotation(position, rotation);
        }

        private void Fly()
        {
            bool rising = flyAction.action.IsPressed();
            Vector3 position = transform.position;
            float height = position.y;

            if (rising)
            {
                height += riseSpeed * Time.unscaledDeltaTime;
            }
            else if (height > groundHeight)
            {
                float speed = descendAction.action.IsPressed() ? descendSpeed : driftSpeed;
                height -= speed * Time.unscaledDeltaTime;
            }

            height = Mathf.Clamp(height, groundHeight, maxHeight);

            if (height != position.y)
            {
                position.y = height;
                transform.position = position;
            }

            float vertical = rising ? 1f : height > groundHeight ? -1f : 0f;
            animator.SetFloat(verticalHash, vertical);
        }
    }
}
