using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.Gameplay
{
    public class PlayerPuppet : MonoBehaviour, ICheckpointState
    {
        private static readonly int FadeId = Shader.PropertyToID("_Fade");
        private static readonly int PresenceId = Shader.PropertyToID("_Presence");
        private static readonly int BondId = Animator.StringToHash("Bond");
        private static readonly int BondCastId = Animator.StringToHash("BondCast");
        private static readonly int BondHoldId = Animator.StringToHash("BondHold");

        [Header("Settings")]
        [SerializeField] private float castRange = 12f;
        [SerializeField] private float tetherRange = 18f;
        [SerializeField] private float aimRadius = 0.6f;
        [SerializeField] private float bodyHeight = 2f;
        [SerializeField] private int maxWillpower = 1;
        [SerializeField] private bool unlocked = true;
        [SerializeField] private float turnSpeed = 10f;
        [SerializeField] private float bondAnimationFade = 0.1f;

        [Header("Beam")]
        [SerializeField] private float beamSpeed = 10f;
        [SerializeField] private float minCastDuration = 0.5f;
        [SerializeField] private float effectHeight = 1.2f;
        [SerializeField] private float maxSag = 0.5f;
        [SerializeField] private int beamPoints = 16;

        [Header("Range Ring")]
        [SerializeField] private int ringPoints = 72;
        [SerializeField] private float ringHeight = 0.1f;
        [SerializeField, Range(0f, 1f)] private float ringMinAlpha = 0.3f;

        [Header("Range Wall")]
        [SerializeField, Range(0f, 1f)] private float wallStartFraction = 0.7f;

        [Header("Spirit Body")]
        [SerializeField, Range(0f, 1f)] private float possessedPresence = 0.27f;
        [SerializeField] private float presenceFadeSpeed = 4f;

        [Header("Camera")]
        [SerializeField] private float puppetCameraScale = 1.5f;
        [SerializeField] private float cameraScaleSpeed = 1.5f;
        [SerializeField] private float shakeDuration = 0.5f;
        [SerializeField] private float shakeAngle = 2.5f;
        [SerializeField] private float shakeFrequency = 30f;

        [Header("References")]
        [SerializeField] private InputActionReference puppetAction;
        [SerializeField] private CinemachineCamera followCamera;
        [SerializeField] private CinemachineOrbitalFollow orbit;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private PlayerThrower thrower;
        [SerializeField] private Transform spiritCameraTarget;
        [SerializeField] private Renderer spiritRenderer;
        [SerializeField] private GameObject[] spiritEffects;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform beamOrigin;
        [SerializeField] private Transform beamHead;
        [SerializeField] private LineRenderer beam;
        [SerializeField] private LineRenderer rangeRing;
        [SerializeField] private PuppetRangeWall rangeWall;
        [SerializeField] private ParticleSystem possessionBurst;

        private Transform burstTransform;
        private MaterialPropertyBlock ringBlock;
        private MaterialPropertyBlock spiritBlock;
        private float presence = 1f;
        private Vector3[] beamBuffer;
        private Vector3[] ringBuffer;
        private PuppetTarget aimed;
        private PuppetTarget castTarget;
        private float castTime;
        private float castDuration;
        private float castEased;
        private float shakeTime;
        private PuppetTarget savedBody;
        private Vector3 savedPosition;
        private Quaternion savedRotation;
        private bool savedUnlocked;

        public event Action PossessionChanged;
        public event Action<PuppetTarget> Possessed;
        public event Action<PuppetTarget> Rejected;

        public bool Unlocked => unlocked;
        public PuppetTarget Current { get; private set; }
        public bool IsCasting { get; private set; }
        public float RangeFraction { get; private set; }
        public float TetherRange => tetherRange;

        private void Awake()
        {
            burstTransform = possessionBurst.transform;
            ringBlock = new MaterialPropertyBlock();
            spiritBlock = new MaterialPropertyBlock();
            beamBuffer = new Vector3[beamPoints];
            ringBuffer = new Vector3[ringPoints];
            beam.positionCount = beamPoints;
            rangeRing.positionCount = ringPoints;
            beam.enabled = false;
            rangeRing.enabled = false;
            orbit.RadialAxis.Range = new Vector2(1f, puppetCameraScale);
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        private void OnEnable()
        {
            puppetAction.action.performed += OnPuppetPerformed;
            puppetAction.action.Enable();
        }

        private void OnDisable()
        {
            puppetAction.action.performed -= OnPuppetPerformed;
            puppetAction.action.Disable();
        }

        private void Update()
        {
            UpdateCameraScale();
            UpdatePresence();

            if (IsCasting)
            {
                UpdateCast();
            }
            else if (Current == null)
            {
                if (unlocked)
                {
                    UpdateAim();
                }
            }
            else
            {
                UpdatePossession();
            }
        }

        private void LateUpdate()
        {
            Vector3 from = beamOrigin.position;

            if (IsCasting)
            {
                DrawBeam(from, Vector3.Lerp(from, castTarget.BondPoint.position, castEased), 0f);
            }
            else if (Current != null)
            {
                DrawBeam(from, Current.BondPoint.position, maxSag * (1f - RangeFraction));
            }
        }

        public void SetUnlocked(bool value)
        {
            unlocked = value;

            if (!value && aimed != null)
            {
                aimed.SetAimed(false);
                aimed = null;
            }
        }

        private void OnPuppetPerformed(InputAction.CallbackContext context)
        {
            if (IsCasting || !unlocked)
            {
                return;
            }

            if (Current != null)
            {
                Leave();
                return;
            }

            if (aimed != null)
            {
                BeginCast(aimed);
            }
        }

        private void UpdateAim()
        {
            PuppetTarget target = FindAimedTarget();

            if (target == aimed)
            {
                return;
            }

            if (aimed != null)
            {
                aimed.SetAimed(false);
            }

            aimed = target;

            if (aimed != null)
            {
                aimed.SetAimed(true);
            }
        }

        private PuppetTarget FindAimedTarget()
        {
            Vector3 origin = cameraTransform.position;
            Vector3 direction = cameraTransform.forward;
            Vector3 position = transform.position;
            Vector3 height = Vector3.up * effectHeight;
            PuppetTarget best = null;
            float bestSqrDistance = aimRadius * aimRadius;
            float sqrCastRange = castRange * castRange;

            for (int i = 0; i < PuppetTarget.Active.Count; i++)
            {
                PuppetTarget target = PuppetTarget.Active[i];
                Vector3 targetPosition = target.transform.position;
                Vector3 flat = targetPosition - position;
                flat.y = 0f;

                if (flat.sqrMagnitude > sqrCastRange)
                {
                    continue;
                }

                float along = Vector3.Dot(targetPosition + height - origin, direction);

                if (along <= 0f)
                {
                    continue;
                }

                Vector3 offset = origin + direction * along - targetPosition;
                float excess = Mathf.Max(0f, Mathf.Max(-offset.y, offset.y - bodyHeight));
                float sqrDistance = offset.x * offset.x + offset.z * offset.z + excess * excess;

                if (sqrDistance <= bestSqrDistance)
                {
                    best = target;
                    bestSqrDistance = sqrDistance;
                }
            }

            if (best == null)
            {
                return null;
            }

            bool blocked = Physics.Linecast(position + height, best.transform.position + height, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && hit.collider != best.Controller;

            return blocked ? null : best;
        }

        private void BeginCast(PuppetTarget target)
        {
            aimed.SetAimed(false);
            aimed = null;
            castTarget = target;
            castTime = 0f;
            castDuration = Mathf.Max(minCastDuration, Vector3.Distance(transform.position, target.transform.position) / beamSpeed);
            castEased = 0f;
            beamHead.position = spiritCameraTarget.position;
            followCamera.Follow = beamHead;
            beam.enabled = true;
            IsCasting = true;
            animator.SetBool(BondId, true);
            animator.CrossFadeInFixedTime(BondCastId, bondAnimationFade);
        }

        private void UpdateCast()
        {
            castTime += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(castTime / castDuration);
            castEased = progress * progress;

            FaceTarget(castTarget.transform.position);
            beamHead.position = Vector3.Lerp(spiritCameraTarget.position, castTarget.CameraTarget.position, castEased);

            if (progress < 1f)
            {
                return;
            }

            if (castTarget.Willpower > maxWillpower)
            {
                Reject();
            }
            else
            {
                Enter(castTarget);
            }
        }

        private void UpdatePossession()
        {
            Vector3 offset = Current.transform.position - transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;

            if (distance > tetherRange)
            {
                Leave();
                return;
            }

            FaceTarget(Current.transform.position);

            RangeFraction = distance / tetherRange;
            ringBlock.SetFloat(FadeId, Mathf.Lerp(ringMinAlpha, 1f, RangeFraction * RangeFraction));
            rangeRing.SetPropertyBlock(ringBlock);
            rangeWall.SetProximity(Current.transform.position, Mathf.InverseLerp(wallStartFraction, 1f, RangeFraction));

            if (shakeTime > 0f)
            {
                shakeTime = Mathf.Max(0f, shakeTime - Time.unscaledDeltaTime);
                followCamera.Lens.Dutch = Mathf.Sin(shakeTime * shakeFrequency) * shakeAngle * (shakeTime / shakeDuration);
            }
        }

        private void FaceTarget(Vector3 targetPosition)
        {
            Vector3 direction = targetPosition - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.unscaledDeltaTime);
        }

        private void UpdateCameraScale()
        {
            float target = Current != null && !thrower.IsAiming ? puppetCameraScale : 1f;
            float value = orbit.RadialAxis.Value;

            if (value != target)
            {
                orbit.RadialAxis.Value = Mathf.MoveTowards(value, target, cameraScaleSpeed * Time.unscaledDeltaTime);
            }
        }

        private void UpdatePresence()
        {
            float target = Current != null ? possessedPresence : 1f;

            if (presence == target)
            {
                return;
            }

            presence = Mathf.MoveTowards(presence, target, presenceFadeSpeed * Time.unscaledDeltaTime);
            spiritRenderer.GetPropertyBlock(spiritBlock);
            spiritBlock.SetFloat(PresenceId, presence);
            spiritRenderer.SetPropertyBlock(spiritBlock);
        }

        private void SetSpiritEffectsActive(bool active)
        {
            for (int i = 0; i < spiritEffects.Length; i++)
            {
                spiritEffects[i].SetActive(active);
            }
        }

        private void Enter(PuppetTarget target)
        {
            IsCasting = false;
            castTarget = null;
            Current = target;
            target.SetPossessed(true);
            RangeFraction = 0f;
            shakeTime = shakeDuration;
            SetSpiritEffectsActive(false);
            followCamera.Follow = target.CameraTarget;
            beam.enabled = true;
            animator.SetBool(BondId, true);
            ShowRing();
            rangeWall.Show(transform.position, tetherRange);
            PlayBurst(target.transform.position + Vector3.up * effectHeight);
            SetSpiritObjectsVisible(false);
            PossessionChanged?.Invoke();
            Possessed?.Invoke(target);
        }

        private void Reject()
        {
            PuppetTarget rejected = castTarget;
            PlayBurst(rejected.transform.position + Vector3.up * effectHeight);
            EndCast();
            Rejected?.Invoke(rejected);
        }

        private void EndCast()
        {
            IsCasting = false;
            castTarget = null;
            beam.enabled = false;
            animator.SetBool(BondId, false);
            followCamera.Follow = spiritCameraTarget;
        }

        public void Release()
        {
            if (IsCasting)
            {
                EndCast();
            }
            else if (Current != null)
            {
                Leave();
            }
        }

        public void Capture()
        {
            savedBody = Current;
            savedPosition = transform.position;
            savedRotation = transform.rotation;
            savedUnlocked = unlocked;
        }

        public void Restore()
        {
            transform.SetPositionAndRotation(savedPosition, savedRotation);
            unlocked = savedUnlocked;

            if (aimed != null)
            {
                aimed.SetAimed(false);
                aimed = null;
            }

            if (savedBody != null)
            {
                Enter(savedBody);
                animator.CrossFadeInFixedTime(BondHoldId, bondAnimationFade);
            }
        }

        private void Leave()
        {
            PlayBurst(Current.transform.position + Vector3.up * effectHeight);

            Current.SetPossessed(false);
            Current = null;
            RangeFraction = 0f;
            shakeTime = 0f;
            followCamera.Lens.Dutch = 0f;
            beam.enabled = false;
            rangeRing.enabled = false;
            animator.SetBool(BondId, false);
            rangeWall.Hide();
            SetSpiritEffectsActive(true);
            followCamera.Follow = spiritCameraTarget;
            SetSpiritObjectsVisible(true);
            PossessionChanged?.Invoke();
        }

        private void DrawBeam(Vector3 from, Vector3 to, float sag)
        {
            int last = beamPoints - 1;

            for (int i = 0; i < beamPoints; i++)
            {
                float t = i / (float)last;
                Vector3 point = Vector3.Lerp(from, to, t);
                point.y -= sag * 4f * t * (1f - t);
                beamBuffer[i] = point;
            }

            beam.SetPositions(beamBuffer);
        }

        private void ShowRing()
        {
            Vector3 center = transform.position + Vector3.up * ringHeight;
            float step = Mathf.PI * 2f / ringPoints;

            for (int i = 0; i < ringPoints; i++)
            {
                float angle = i * step;
                ringBuffer[i] = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * tetherRange;
            }

            rangeRing.SetPositions(ringBuffer);
            ringBlock.SetFloat(FadeId, ringMinAlpha);
            rangeRing.SetPropertyBlock(ringBlock);
            rangeRing.enabled = true;
        }

        private void PlayBurst(Vector3 position)
        {
            burstTransform.position = position;
            possessionBurst.Play();
        }

        private static void SetSpiritObjectsVisible(bool visible)
        {
            for (int i = 0; i < SpiritOnlyObject.Active.Count; i++)
            {
                SpiritOnlyObject.Active[i].SetVisible(visible);
            }
        }
    }
}
