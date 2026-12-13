using Unity.Cinemachine;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class CameraFocus : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float aimWeight = 0.3f;
        [SerializeField] private float maxAimOffset = 1f;
        [SerializeField] private float fovReduction = 5f;
        [SerializeField] private float blendDuration = 1.2f;

        [Header("References")]
        [SerializeField] private CinemachineCamera cinemachineCamera;
        [SerializeField] private CinemachineRotationComposer composer;
        [SerializeField] private CinemachineOrbitalFollow orbit;

        private Transform focusPoint;
        private Vector3 defaultOffset;
        private float defaultFov;
        private float yawLimit;
        private float blend;
        private float targetBlend;

        private void Awake()
        {
            defaultOffset = composer.TargetOffset;
            defaultFov = cinemachineCamera.Lens.FieldOfView;
        }

        private void Update()
        {
            if (blend <= 0f && targetBlend <= 0f)
            {
                return;
            }

            blend = Mathf.MoveTowards(blend, targetBlend, Time.unscaledDeltaTime / blendDuration);
            float eased = Mathf.SmoothStep(0f, 1f, blend);

            Transform target = cinemachineCamera.LookAt;
            Vector3 toFocus = focusPoint.position - target.position;
            Vector3 worldOffset = Vector3.ClampMagnitude(toFocus * aimWeight, maxAimOffset) * eased;
            composer.TargetOffset = defaultOffset + Quaternion.Inverse(target.rotation) * worldOffset;
            cinemachineCamera.Lens.FieldOfView = defaultFov - fovReduction * eased;

            if (targetBlend > 0f)
            {
                LimitYaw(toFocus, eased);
            }
        }

        public void Focus(Transform point, float yawOffset)
        {
            focusPoint = point;
            yawLimit = yawOffset;
            targetBlend = 1f;
        }

        public void Release()
        {
            targetBlend = 0f;
        }

        private void LimitYaw(Vector3 toFocus, float eased)
        {
            float focusYaw = Mathf.Atan2(toFocus.x, toFocus.z) * Mathf.Rad2Deg;
            float allowed = Mathf.Lerp(180f, yawLimit, eased);
            float offset = Mathf.DeltaAngle(focusYaw, orbit.HorizontalAxis.Value);
            float clamped = Mathf.Clamp(offset, -allowed, allowed);

            if (clamped != offset)
            {
                orbit.HorizontalAxis.Value = Mathf.DeltaAngle(0f, focusYaw + clamped);
            }
        }
    }
}
