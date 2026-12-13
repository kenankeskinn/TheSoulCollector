using TheSoulCollector.Gameplay;
using TMPro;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class NpcNameUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float range = 15f;
        [SerializeField] private float aimRadius = 0.6f;
        [SerializeField] private float fadeSpeed = 6f;
        [SerializeField] private float eyeHeight = 1.2f;

        [Header("References")]
        [SerializeField] private Camera viewCamera;
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private RectTransform label;
        [SerializeField] private TMP_Text text;
        [SerializeField] private CanvasGroup group;

        private Transform viewTransform;
        private Transform playerTransform;
        private NpcName shown;

        private void Awake()
        {
            viewTransform = viewCamera.transform;
            playerTransform = playerPuppet.transform;
            group.alpha = 0f;
        }

        private void LateUpdate()
        {
            NpcName target = FindTarget();

            if (target != null && target != shown)
            {
                shown = target;
                text.text = target.DisplayName;
            }

            group.alpha = Mathf.MoveTowards(group.alpha, target != null ? 1f : 0f, fadeSpeed * Time.unscaledDeltaTime);

            if (shown == null || group.alpha <= 0f)
            {
                return;
            }

            Vector3 screen = viewCamera.WorldToScreenPoint(shown.LabelPoint.position);

            if (screen.z <= 0f)
            {
                group.alpha = 0f;
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out Vector2 local);
            label.anchoredPosition = local;
        }

        private NpcName FindTarget()
        {
            Vector3 origin = viewTransform.position;
            Vector3 direction = viewTransform.forward;
            Transform body = playerPuppet.Current != null ? playerPuppet.Current.transform : playerTransform;
            Vector3 bodyPosition = body.position;
            float sqrRange = range * range;
            float bestSqrDistance = aimRadius * aimRadius;
            NpcName best = null;

            for (int i = 0; i < NpcName.Active.Count; i++)
            {
                NpcName candidate = NpcName.Active[i];

                if (candidate.transform == body || !candidate.IsVisible)
                {
                    continue;
                }

                Vector3 basePosition = candidate.transform.position;

                if ((basePosition - bodyPosition).sqrMagnitude > sqrRange)
                {
                    continue;
                }

                float height = candidate.LabelPoint.position.y - basePosition.y;
                float along = Vector3.Dot(basePosition + Vector3.up * (height * 0.5f) - origin, direction);

                if (along <= 0f)
                {
                    continue;
                }

                Vector3 offset = origin + direction * along - basePosition;
                float excess = Mathf.Max(0f, Mathf.Max(-offset.y, offset.y - height));
                float sqrDistance = offset.x * offset.x + offset.z * offset.z + excess * excess;

                if (sqrDistance <= bestSqrDistance)
                {
                    best = candidate;
                    bestSqrDistance = sqrDistance;
                }
            }

            if (best == null)
            {
                return null;
            }

            Vector3 chest = best.transform.position + Vector3.up * ((best.LabelPoint.position.y - best.transform.position.y) * 0.7f);

            if (Physics.Linecast(bodyPosition + Vector3.up * eyeHeight, chest, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(best.transform)
                && !hit.transform.IsChildOf(body)
                && !hit.transform.IsChildOf(playerTransform))
            {
                return null;
            }

            return best;
        }
    }
}
