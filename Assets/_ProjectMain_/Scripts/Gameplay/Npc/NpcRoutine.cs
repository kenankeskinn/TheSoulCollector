using System;
using UnityEngine;
using UnityEngine.Events;

namespace TheSoulCollector.Gameplay
{
    public class NpcRoutine : MonoBehaviour, ICheckpointState
    {
        private struct Snapshot
        {
            public Vector3 position;
            public Quaternion rotation;
            public int index;
            public bool waiting;
            public bool paused;
            public bool finished;
            public float waitTimer;
            public float walkTimer;
            public float resumeTimer;
            public bool returning;
            public bool idle;
            public Vector3 homePosition;
            public Quaternion homeRotation;
        }

        [Serializable]
        public class Step
        {
            [SerializeField] private Transform point;
            [SerializeField] private float waitTime = 3f;
            [SerializeField] private bool facePointDirection;
            [SerializeField] private UnityEvent onArrived;
            [SerializeField] private UnityEvent onDeparted;

            public Transform Point => point;
            public float WaitTime => waitTime;
            public bool FacePointDirection => facePointDirection;
            public UnityEvent OnArrived => onArrived;
            public UnityEvent OnDeparted => onDeparted;
        }

        [Header("Settings")]
        [SerializeField] private float walkSpeed = 1.6f;
        [SerializeField] private float turnSpeed = 6f;
        [SerializeField] private float arriveDistance = 0.3f;
        [SerializeField] private float stuckTimeout = 15f;
        [SerializeField] private float resumeDelay = 2f;
        [SerializeField] private bool loop = true;
        [SerializeField] private bool startIdle;

        [Header("Return Home")]
        [SerializeField] private bool returnHome;
        [SerializeField] private float returnDelay = 5f;

        [Header("Routine")]
        [SerializeField] private Step[] steps;

        [Header("References")]
        [SerializeField] private CharacterController controller;

        private int index;
        private bool waiting;
        private bool paused;
        private bool finished;
        private float waitTimer;
        private float walkTimer;
        private float resumeTimer;
        private bool returning;
        private bool idle;
        private Vector3 homePosition;
        private Quaternion homeRotation;
        private Snapshot saved;

        public int StepIndex => index;
        public bool IsWaiting => waiting;

        private void Awake()
        {
            homePosition = transform.position;
            homeRotation = transform.rotation;
            idle = startIdle;
            CheckpointManager.Register(this);
        }

        private void OnDestroy()
        {
            CheckpointManager.Unregister(this);
        }

        private void Update()
        {
            if (paused)
            {
                return;
            }

            if (resumeTimer > 0f)
            {
                resumeTimer -= Time.deltaTime;
                return;
            }

            if (returning)
            {
                ReturnHome();
                return;
            }

            if (finished)
            {
                return;
            }

            if (idle || steps.Length == 0)
            {
                return;
            }

            if (waiting)
            {
                Wait();
            }
            else
            {
                Walk();
            }
        }

        public void SetPaused(bool value)
        {
            if (paused == value)
            {
                return;
            }

            paused = value;
            walkTimer = 0f;

            if (!value)
            {
                resumeTimer = resumeDelay;

                if (!returnHome)
                {
                    return;
                }

                if (finished)
                {
                    finished = false;
                    index = FindReturnStep();
                    resumeTimer = returnDelay;
                }
                else if (idle || steps.Length == 0)
                {
                    returning = true;
                    resumeTimer = returnDelay;
                }

                return;
            }

            if (waiting)
            {
                waiting = false;
                steps[index].OnDeparted.Invoke();
            }
        }

        public void Begin()
        {
            idle = false;
        }

        public void Continue()
        {
            if (waiting)
            {
                waitTimer = 0f;
            }
        }

        public void JumpTo(int step)
        {
            Transform point = steps[step].Point;
            bool controllerEnabled = controller.enabled;
            controller.enabled = false;
            transform.SetPositionAndRotation(point.position, point.rotation);
            controller.enabled = controllerEnabled;
            index = step;
            walkTimer = 0f;
            Arrive();
        }

        public void Capture()
        {
            saved.position = transform.position;
            saved.rotation = transform.rotation;
            saved.index = index;
            saved.waiting = waiting;
            saved.paused = paused;
            saved.finished = finished;
            saved.waitTimer = waitTimer;
            saved.walkTimer = walkTimer;
            saved.resumeTimer = resumeTimer;
            saved.returning = returning;
            saved.idle = idle;
            saved.homePosition = homePosition;
            saved.homeRotation = homeRotation;
        }

        public void Restore()
        {
            bool controllerEnabled = controller.enabled;
            controller.enabled = false;
            transform.SetPositionAndRotation(saved.position, saved.rotation);
            controller.enabled = controllerEnabled;

            index = saved.index;
            waiting = saved.waiting;
            paused = saved.paused;
            finished = saved.finished;
            waitTimer = saved.waitTimer;
            walkTimer = saved.walkTimer;
            resumeTimer = saved.resumeTimer;
            returning = saved.returning;
            idle = saved.idle;
            homePosition = saved.homePosition;
            homeRotation = saved.homeRotation;
        }

        private void Walk()
        {
            Vector3 offset = steps[index].Point.position - transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude <= arriveDistance * arriveDistance)
            {
                Arrive();
                return;
            }

            walkTimer += Time.deltaTime;

            if (walkTimer > stuckTimeout)
            {
                Advance();
                return;
            }

            Vector3 direction = offset.normalized;
            controller.SimpleMove(direction * walkSpeed);
            Turn(direction);
        }

        private int FindReturnStep()
        {
            Vector3 position = transform.position;
            Vector3 eye = position + Vector3.up * 0.5f;
            int best = steps.Length - 1;
            float bestSqrDistance = float.MaxValue;

            for (int i = 0; i < steps.Length; i++)
            {
                Vector3 point = steps[i].Point.position;
                float sqrDistance = (point - position).sqrMagnitude;

                if (sqrDistance < bestSqrDistance && !Physics.Linecast(eye, point + Vector3.up * 0.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    best = i;
                    bestSqrDistance = sqrDistance;
                }
            }

            return best;
        }

        private void ReturnHome()
        {
            Vector3 offset = homePosition - transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude > arriveDistance * arriveDistance)
            {
                walkTimer += Time.deltaTime;

                if (walkTimer <= stuckTimeout)
                {
                    Vector3 direction = offset.normalized;
                    controller.SimpleMove(direction * walkSpeed);
                    Turn(direction);
                    return;
                }
            }

            Turn(homeRotation * Vector3.forward);

            if (Quaternion.Angle(transform.rotation, homeRotation) < 2f)
            {
                returning = false;
                walkTimer = 0f;
            }
        }

        private void Wait()
        {
            Step step = steps[index];

            if (step.FacePointDirection)
            {
                Turn(step.Point.forward);
            }

            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                waiting = false;
                step.OnDeparted.Invoke();
                Advance();
            }
        }

        private void Arrive()
        {
            waiting = true;
            waitTimer = steps[index].WaitTime;
            steps[index].OnArrived.Invoke();
        }

        private void Advance()
        {
            walkTimer = 0f;
            index++;

            if (index < steps.Length)
            {
                return;
            }

            if (loop)
            {
                index = 0;
                return;
            }

            Transform last = steps[steps.Length - 1].Point;
            homePosition = last.position;
            homeRotation = last.rotation;
            returning = returnHome;
            index = 0;
            finished = true;
        }

        private void Turn(Vector3 direction)
        {
            direction.y = 0f;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }
}
