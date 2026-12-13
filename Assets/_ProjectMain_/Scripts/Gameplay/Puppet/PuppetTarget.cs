using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [AutoStaticsCleanup]
    public partial class PuppetTarget : MonoBehaviour, ICheckpointState
    {
        public static readonly List<PuppetTarget> Active = new List<PuppetTarget>();

        private static readonly int FadeId = Shader.PropertyToID("_Fade");

        [Header("Settings")]
        [SerializeField] private int willpower = 1;
        [SerializeField] private float moveSpeed = 3.5f;
        [SerializeField] private float turnSpeed = 10f;
        [SerializeField] private float auraFadeSpeed = 8f;

        [Header("References")]
        [SerializeField] private CharacterController controller;
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private GameObject aliveVisual;
        [SerializeField] private GameObject deadVisual;
        [SerializeField] private Transform handPoint;
        [SerializeField] private Transform bondPoint;
        [SerializeField] private Renderer aimAura;
        [SerializeField] private NpcRoutine routine;

        private MaterialPropertyBlock auraBlock;
        private float auraAmount;
        private float auraTarget;
        private bool savedDead;
        private int savedWillpower;

        public int Willpower => willpower;
        public Transform CameraTarget => cameraTarget;
        public Transform HandPoint => handPoint;
        public Transform BondPoint => bondPoint;
        public CharacterController Controller => controller;
        public bool IsDead { get; private set; }

        private void Awake()
        {
            auraBlock = new MaterialPropertyBlock();
            aimAura.enabled = false;
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        private void OnEnable()
        {
            if (!IsDead)
            {
                Active.Add(this);
            }
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        private void Update()
        {
            if (auraAmount == auraTarget)
            {
                return;
            }

            auraAmount = Mathf.MoveTowards(auraAmount, auraTarget, auraFadeSpeed * Time.unscaledDeltaTime);
            aimAura.enabled = auraAmount > 0f;
            aimAura.GetPropertyBlock(auraBlock);
            auraBlock.SetFloat(FadeId, auraAmount);
            aimAura.SetPropertyBlock(auraBlock);
        }

        public void SetAimed(bool value)
        {
            auraTarget = value ? 1f : 0f;
        }

        public void SetPossessed(bool value)
        {
            routine.SetPaused(value);

            if (value)
            {
                SnapToGround();
            }

            controller.enableOverlapRecovery = !value;

            for (int i = 0; i < Active.Count; i++)
            {
                if (Active[i] != this)
                {
                    Physics.IgnoreCollision(controller, Active[i].controller, value);
                }
            }
        }

        private void SnapToGround()
        {
            Vector3 position = transform.position;
            float centerHeight = controller.center.y;
            Vector3 origin = position + Vector3.up * centerHeight;

            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, centerHeight + 0.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return;
            }

            float bottomOffset = centerHeight - controller.height * 0.5f;
            position.y = hit.point.y - bottomOffset + controller.skinWidth;
            controller.enabled = false;
            transform.position = position;
            controller.enabled = true;
        }

        public void SetWillpower(int value)
        {
            willpower = value;
        }

        public void Move(Vector3 direction)
        {
            controller.SimpleMove(direction * moveSpeed);

            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
        }

        public void Die()
        {
            IsDead = true;
            Active.Remove(this);
            routine.SetPaused(true);
            controller.enabled = false;
            aliveVisual.SetActive(false);
            deadVisual.SetActive(true);
        }

        public void Capture()
        {
            savedDead = IsDead;
            savedWillpower = willpower;
        }

        public void Restore()
        {
            willpower = savedWillpower;

            if (!IsDead || savedDead)
            {
                return;
            }

            IsDead = false;
            controller.enabled = true;
            aliveVisual.SetActive(true);
            deadVisual.SetActive(false);

            if (isActiveAndEnabled)
            {
                Active.Add(this);
            }
        }
    }
}
