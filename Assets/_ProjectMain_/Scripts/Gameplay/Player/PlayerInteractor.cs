using TheSoulCollector.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheSoulCollector.Gameplay
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float range = 2.5f;
        [SerializeField] private float maxAngle = 70f;
        [SerializeField] private float maxHeightDifference = 2f;
        [SerializeField] private float dialogueTurnSpeed = 8f;

        [Header("Spirit Aim")]
        [SerializeField] private float aimRange = 12f;
        [SerializeField] private float aimRadius = 0.7f;
        [SerializeField] private float aimHeight = 1.8f;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private DialogueRunner dialogueRunner;
        [SerializeField] private InteractionPromptUI promptUI;
        [SerializeField] private InspectUI inspectUI;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private SafeDialMinigame safeDial;

        private Transform dialoguePartner;

        public Interactable Target { get; private set; }
        public PlayerInventory Inventory => inventory;
        public PlayerPuppet Puppet => playerPuppet;

        private void OnEnable()
        {
            interactAction.action.performed += OnInteractPerformed;
            interactAction.action.Enable();
            dialogueRunner.RunningChanged += OnDialogueRunningChanged;

            if (safeDial != null)
            {
                safeDial.RunningChanged += OnSafeDialRunningChanged;
            }
        }

        private void OnDisable()
        {
            interactAction.action.performed -= OnInteractPerformed;
            interactAction.action.Disable();
            dialogueRunner.RunningChanged -= OnDialogueRunningChanged;

            if (safeDial != null)
            {
                safeDial.RunningChanged -= OnSafeDialRunningChanged;
            }
        }

        private void Update()
        {
            if (dialoguePartner != null)
            {
                FaceDialoguePartner();
            }

            Interactable found = IsBusy ? null : FindTarget();

            if (found == Target)
            {
                return;
            }

            if (Target != null)
            {
                Target.SetHighlighted(false);
            }

            Target = found;

            if (Target != null)
            {
                Target.SetHighlighted(true);
                promptUI.Show(Target.Prompt);
            }
            else
            {
                promptUI.Hide();
            }
        }

        private bool SafeDialRunning => safeDial != null && safeDial.IsRunning;

        private bool IsBusy => dialogueRunner.IsRunning || inspectUI.IsOpen || SafeDialRunning;

        private Interactable FindTarget()
        {
            if (playerPuppet.Current == null)
            {
                return FindAimedTarget();
            }

            Transform body = playerPuppet.Current.transform;
            InteractionMode mode = InteractionMode.Puppet;
            Vector3 origin = body.position;
            Vector3 forward = body.forward;
            float minDot = Mathf.Cos(maxAngle * Mathf.Deg2Rad);
            float nearestSqrDistance = range * range;
            Interactable nearest = null;

            for (int i = 0; i < Interactable.Active.Count; i++)
            {
                Interactable candidate = Interactable.Active[i];

                if (candidate.Mode != mode || !candidate.CanInteract(this))
                {
                    continue;
                }

                Vector3 offset = candidate.transform.position - origin;

                if (Mathf.Abs(offset.y) > maxHeightDifference)
                {
                    continue;
                }

                offset.y = 0f;
                float sqrDistance = offset.sqrMagnitude;

                if (sqrDistance > nearestSqrDistance)
                {
                    continue;
                }

                if (sqrDistance > 0.01f && Vector3.Dot(offset.normalized, forward) < minDot)
                {
                    continue;
                }

                nearest = candidate;
                nearestSqrDistance = sqrDistance;
            }

            return nearest;
        }

        private Interactable FindAimedTarget()
        {
            Vector3 origin = cameraTransform.position;
            Vector3 direction = cameraTransform.forward;
            Vector3 position = transform.position;
            float sqrRange = aimRange * aimRange;
            float bestSqrDistance = aimRadius * aimRadius;
            Interactable best = null;

            for (int i = 0; i < Interactable.Active.Count; i++)
            {
                Interactable candidate = Interactable.Active[i];

                if (candidate.Mode != InteractionMode.Spirit || !candidate.CanInteract(this))
                {
                    continue;
                }

                Vector3 candidatePosition = candidate.transform.position;
                Vector3 flat = candidatePosition - position;
                flat.y = 0f;

                if (flat.sqrMagnitude > sqrRange)
                {
                    continue;
                }

                float along = Vector3.Dot(candidatePosition + Vector3.up * (aimHeight * 0.5f) - origin, direction);

                if (along <= 0f)
                {
                    continue;
                }

                Vector3 offset = origin + direction * along - candidatePosition;
                float excess = Mathf.Max(0f, Mathf.Max(-offset.y, offset.y - aimHeight));
                float sqrDistance = offset.x * offset.x + offset.z * offset.z + excess * excess;

                if (sqrDistance <= bestSqrDistance)
                {
                    best = candidate;
                    bestSqrDistance = sqrDistance;
                }
            }

            return best;
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (dialogueRunner.IsRunning || SafeDialRunning)
            {
                return;
            }

            if (inspectUI.IsOpen)
            {
                inspectUI.Hide();
                playerMovement.Locked = false;
                return;
            }

            if (Target != null)
            {
                Target.Interact(this);
            }
            else if (playerPuppet.Current != null)
            {
                inventory.Drop();
            }
        }

        public void ShowInspect(string text)
        {
            inspectUI.Show(text);
            playerMovement.Locked = true;
        }

        public void StartDialogue(DialogueData dialogue, Transform partner)
        {
            dialogueRunner.Play(dialogue);
            dialoguePartner = dialogueRunner.IsRunning ? partner : null;
        }

        private void FaceDialoguePartner()
        {
            Transform body = playerPuppet.Current != null ? playerPuppet.Current.transform : transform;
            Vector3 direction = dialoguePartner.position - body.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(direction), dialogueTurnSpeed * Time.unscaledDeltaTime);
        }

        private void OnDialogueRunningChanged(bool running)
        {
            playerMovement.Locked = running;

            if (!running)
            {
                dialoguePartner = null;
            }
        }

        private void OnSafeDialRunningChanged(bool running)
        {
            playerMovement.Locked = running;
        }
    }
}
