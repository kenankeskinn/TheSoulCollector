using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.Gameplay
{
    public class PlayerThrower : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float throwSpeed = 14f;
        [SerializeField] private float aimDistance = 40f;
        [SerializeField] private float aimRadius = 3f;
        [SerializeField] private float aimScreenX = -0.32f;
        [SerializeField] private float zoomSpeed = 5f;
        [SerializeField] private float turnSpeed = 15f;
        [SerializeField] private int arcPoints = 30;
        [SerializeField] private float arcTimeStep = 0.05f;

        [Header("References")]
        [SerializeField] private InputActionReference aimAction;
        [SerializeField] private InputActionReference throwAction;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private CinemachineOrbitalFollow orbital;
        [SerializeField] private CinemachineRotationComposer composer;
        [SerializeField] private LineRenderer arc;

        private float defaultRadius;
        private float defaultScreenX;
        private float aimBlend;
        private Vector3[] arcBuffer;
        private readonly RaycastHit[] hitBuffer = new RaycastHit[16];

        public bool IsAiming { get; private set; }
        public event Action<bool> AimChanged;

        private void Awake()
        {
            defaultRadius = orbital.Radius;
            defaultScreenX = composer.Composition.ScreenPosition.x;
            arcBuffer = new Vector3[arcPoints];
            arc.positionCount = arcPoints;
            arc.enabled = false;
        }

        private void OnEnable()
        {
            throwAction.action.performed += OnThrowPerformed;
            aimAction.action.Enable();
            throwAction.action.Enable();
        }

        private void OnDisable()
        {
            throwAction.action.performed -= OnThrowPerformed;
            aimAction.action.Disable();
            throwAction.action.Disable();
        }

        private void Update()
        {
            bool wantsAim = aimAction.action.IsPressed() && playerPuppet.Current != null && inventory.Selected != null;

            if (wantsAim != IsAiming)
            {
                SetAiming(wantsAim);
            }

            float targetBlend = IsAiming ? 1f : 0f;

            if (!Mathf.Approximately(aimBlend, targetBlend))
            {
                aimBlend = Mathf.MoveTowards(aimBlend, targetBlend, zoomSpeed * Time.deltaTime);
                orbital.Radius = Mathf.Lerp(defaultRadius, aimRadius, aimBlend);
                composer.Composition.ScreenPosition.x = Mathf.Lerp(defaultScreenX, aimScreenX, aimBlend);
            }

            if (IsAiming)
            {
                UpdateArc();
            }
        }

        private void LateUpdate()
        {
            if (!IsAiming)
            {
                return;
            }

            Vector3 forward = cameraTransform.forward;
            forward.y = 0f;
            Transform body = playerPuppet.Current.transform;
            body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(forward), turnSpeed * Time.deltaTime);
        }

        private Vector3 AimPoint()
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 cameraPosition = cameraTransform.position;
            PuppetTarget body = playerPuppet.Current;
            float bodyDepth = Mathf.Max(0f, Vector3.Dot(body.transform.position - cameraPosition, forward));
            Vector3 rayOrigin = cameraPosition + forward * bodyDepth;
            Vector3 point = rayOrigin + forward * aimDistance;
            float nearest = aimDistance;
            int count = Physics.RaycastNonAlloc(rayOrigin, forward, hitBuffer, aimDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hitBuffer[i];

                if (hit.collider == body.Controller || hit.distance >= nearest)
                {
                    continue;
                }

                nearest = hit.distance;
                point = hit.point;
            }

            return point;
        }

        private Vector3 ThrowVelocity(Vector3 origin)
        {
            Vector3 offset = AimPoint() - origin;
            Vector3 flat = new Vector3(offset.x, 0f, offset.z);
            float distance = flat.magnitude;

            if (distance < 0.01f)
            {
                return offset.normalized * throwSpeed;
            }

            float gravity = -Physics.gravity.y;
            float speedSqr = throwSpeed * throwSpeed;
            float root = speedSqr * speedSqr - gravity * (gravity * distance * distance + 2f * offset.y * speedSqr);
            float angle = root < 0f ? 45f * Mathf.Deg2Rad : Mathf.Atan((speedSqr - Mathf.Sqrt(root)) / (gravity * distance));
            return (flat / distance) * (Mathf.Cos(angle) * throwSpeed) + Vector3.up * (Mathf.Sin(angle) * throwSpeed);
        }

        private void UpdateArc()
        {
            Vector3 origin = playerPuppet.Current.HandPoint.position;
            Vector3 velocity = ThrowVelocity(origin);
            Vector3 gravity = Physics.gravity;

            for (int i = 0; i < arcPoints; i++)
            {
                float time = i * arcTimeStep;
                arcBuffer[i] = origin + velocity * time + 0.5f * time * time * gravity;
            }

            arc.SetPositions(arcBuffer);
        }

        private void OnThrowPerformed(InputAction.CallbackContext context)
        {
            if (!IsAiming)
            {
                return;
            }

            PuppetTarget body = playerPuppet.Current;
            Vector3 velocity = ThrowVelocity(body.HandPoint.position);
            ThrowableItem item = inventory.TakeSelected();
            item.Throw(velocity, body.Controller);
        }

        private void SetAiming(bool value)
        {
            IsAiming = value;
            arc.enabled = value;
            AimChanged?.Invoke(value);
        }
    }
}
