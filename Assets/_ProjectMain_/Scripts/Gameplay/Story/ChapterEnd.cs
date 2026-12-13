using System;
using TheSoulCollector.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheSoulCollector.Gameplay
{
    public class ChapterEnd : MonoBehaviour
    {
        [Serializable]
        private struct Gatherer
        {
            public CharacterController controller;
            public NpcRoutine routine;
            public Transform[] path;
        }

        [Header("Settings")]
        [SerializeField] private float releaseDelay = 1.5f;
        [SerializeField] private float spiritSpeed = 3.5f;
        [SerializeField] private float arriveDistance = 2.5f;
        [SerializeField] private float gatherSpeed = 1.4f;
        [SerializeField] private float turnSpeed = 6f;
        [SerializeField] private float soulRiseHeight = 3f;
        [SerializeField] private float soulRiseDuration = 4f;
        [SerializeField] private float fadeDelay = 2f;
        [SerializeField] private float fadeDuration = 2.5f;
        [SerializeField] private float dialogueDelay = 0.8f;
        [SerializeField] private float menuDelay = 2f;
        [SerializeField] private string mainMenuScene = "MainMenu";

        [Header("Gathering")]
        [SerializeField] private Gatherer[] gatherers;
        [SerializeField] private Transform gatherFocus;

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private Rigidbody playerBody;
        [SerializeField] private Animator spiritAnimator;
        [SerializeField] private Behaviour[] playerControls;
        [SerializeField] private Transform soul;
        [SerializeField] private GameObject soulChain;
        [SerializeField] private HoverMotion soulHover;
        [SerializeField] private Animator soulAnimator;
        [SerializeField] private ScreenFadeUI screenFade;
        [SerializeField] private DialogueRunner dialogueRunner;
        [SerializeField] private DialogueData endDialogue;

        private static readonly int IsMovingId = Animator.StringToHash("IsMoving");
        private static readonly int TalkingId = Animator.StringToHash("Talking");

        private int phase;
        private float timer;
        private bool fading;
        private int[] pathIndex;
        private Vector3 soulStart;
        private Vector3 soulScale;

        private void OnEnable()
        {
            dialogueRunner.Finished += OnDialogueFinished;
        }

        private void OnDisable()
        {
            dialogueRunner.Finished -= OnDialogueFinished;
        }

        private void OnDialogueFinished(DialogueData dialogue)
        {
            if (phase == 4 && dialogue == endDialogue)
            {
                phase = 5;
                timer = 0f;
            }
        }

        public void Begin()
        {
            if (phase != 0)
            {
                return;
            }

            phase = 1;
            timer = 0f;
            pathIndex = new int[gatherers.Length];

            for (int i = 0; i < gatherers.Length; i++)
            {
                gatherers[i].routine.enabled = false;
            }
        }

        private void Update()
        {
            if (phase == 0)
            {
                return;
            }

            timer += Time.deltaTime;
            MoveGatherers();

            if (phase == 1 && timer >= releaseDelay)
            {
                ReleaseSpirit();
            }
            else if (phase == 3)
            {
                FreeSoul();
            }
            else if (phase == 5 && timer >= menuDelay)
            {
                phase = 6;
                SceneManager.LoadScene(mainMenuScene);
            }
        }

        private void FixedUpdate()
        {
            if (phase != 2)
            {
                return;
            }

            Vector3 offset = soul.position - playerBody.position;
            offset.y = 0f;

            if (offset.magnitude <= arriveDistance)
            {
                spiritAnimator.SetBool(IsMovingId, false);
                soulChain.SetActive(false);
                soulHover.enabled = false;
                soulAnimator.SetBool(TalkingId, true);
                soulStart = soul.position;
                soulScale = soul.localScale;
                phase = 3;
                timer = 0f;
                fading = false;
                return;
            }

            Vector3 direction = offset.normalized;
            playerBody.MovePosition(playerBody.position + direction * (spiritSpeed * Time.fixedDeltaTime));
            playerBody.MoveRotation(Quaternion.Slerp(playerBody.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.fixedDeltaTime));
        }

        private void ReleaseSpirit()
        {
            playerPuppet.Release();
            playerMovement.Locked = true;

            for (int i = 0; i < playerControls.Length; i++)
            {
                playerControls[i].enabled = false;
            }

            spiritAnimator.SetBool(IsMovingId, true);
            phase = 2;
        }

        private void FreeSoul()
        {
            float progress = Mathf.Clamp01(timer / soulRiseDuration);
            soul.position = soulStart + Vector3.up * (soulRiseHeight * progress);
            soul.localScale = soulScale * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 1f, progress)));

            if (!fading && timer >= fadeDelay)
            {
                screenFade.FadeTo(1f, fadeDuration);
                fading = true;
            }

            if (progress >= 1f)
            {
                soul.gameObject.SetActive(false);
            }

            if (timer >= fadeDelay + fadeDuration + dialogueDelay)
            {
                dialogueRunner.Play(endDialogue);
                phase = 4;
            }
        }

        private void MoveGatherers()
        {
            for (int i = 0; i < gatherers.Length; i++)
            {
                Gatherer gatherer = gatherers[i];
                Transform body = gatherer.controller.transform;
                Vector3 direction;

                if (pathIndex[i] < gatherer.path.Length)
                {
                    Vector3 offset = gatherer.path[pathIndex[i]].position - body.position;
                    offset.y = 0f;

                    if (offset.magnitude < 0.3f)
                    {
                        pathIndex[i]++;
                        continue;
                    }

                    direction = offset.normalized;
                    gatherer.controller.SimpleMove(direction * gatherSpeed);
                }
                else
                {
                    direction = gatherFocus.position - body.position;
                    direction.y = 0f;
                    gatherer.controller.SimpleMove(Vector3.zero);
                }

                if (direction.sqrMagnitude > 0.0001f)
                {
                    body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
                }
            }
        }
    }
}
