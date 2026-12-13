using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    [AutoStaticsCleanup]
    public partial class SoulBondChain : MonoBehaviour
    {
        public static readonly List<SoulBondChain> Active = new List<SoulBondChain>();

        private static readonly int RevealId = Shader.PropertyToID("_Reveal");
        private static readonly int FadeId = Shader.PropertyToID("_Fade");

        [Header("Settings")]
        [SerializeField] private int pointsPerLink = 24;
        [SerializeField] private float arcHeight = 0.25f;
        [SerializeField] private float originHeight = 1.1f;
        [SerializeField] private float minGrowDuration = 0.4f;
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField] private bool keepOrder;
        [SerializeField] private int maxVisibleNodes;

        [Header("References")]
        [SerializeField] private Transform[] nodes;
        [SerializeField] private LineRenderer line;
        [SerializeField] private GameObject[] nodeMarkers;

        private MaterialPropertyBlock block;
        private Vector3[] points;
        private Transform viewer;
        private Vector3 firstNodePosition;
        private float growDuration;
        private float firstLinkShare;
        private int startNode;
        private float growth;
        private float fade;
        private float targetFade;
        private bool visible;
        private bool animating;

        public bool IsGrowing => visible && targetFade > 0f && growth < 1f;
        public bool IsGrowingFirstLink => IsGrowing && Mathf.SmoothStep(0f, 1f, growth) < firstLinkShare;
        public Vector3 FirstNodePosition => firstNodePosition;

        private int EndNode => maxVisibleNodes > 0 ? Mathf.Min(nodes.Length - 1, startNode + maxVisibleNodes - 1) : nodes.Length - 1;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            AllocatePoints();
            line.enabled = false;
            SetMarkers(false);
        }

        private void OnEnable()
        {
            Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
            visible = false;
            animating = false;
            line.enabled = false;
            SetMarkers(false);
        }

        private void Update()
        {
            if (!visible)
            {
                return;
            }

            WriteLink(0, viewer.position + Vector3.up * originHeight, firstNodePosition);
            line.SetPositions(points);

            if (!animating)
            {
                return;
            }

            float deltaTime = Time.unscaledDeltaTime;

            if (targetFade > 0f)
            {
                growth = Mathf.MoveTowards(growth, 1f, deltaTime / growDuration);
            }

            fade = Mathf.MoveTowards(fade, targetFade, deltaTime / fadeDuration);
            Apply();

            if (targetFade <= 0f)
            {
                if (fade <= 0f)
                {
                    line.enabled = false;
                    visible = false;
                    animating = false;
                    SetMarkers(false);
                }

                return;
            }

            if (growth >= 1f && fade >= 1f)
            {
                animating = false;
            }
        }

        public void Show(Transform viewerTransform, float growSpeed)
        {
            viewer = viewerTransform;
            Vector3 viewerPosition = viewer.position;
            Vector3 first = nodes[startNode].position;
            Vector3 last = nodes[EndNode].position;
            bool reversed = !keepOrder && (last - viewerPosition).sqrMagnitude < (first - viewerPosition).sqrMagnitude;

            float length = BuildPath(reversed);
            growDuration = Mathf.Max(minGrowDuration, length / growSpeed);
            growth = 0f;
            targetFade = 1f;
            line.enabled = true;
            visible = true;
            animating = true;
            SetMarkers(true);
            Apply();
        }

        public void Hide()
        {
            targetFade = 0f;
            animating = visible;
        }

        public void SetStartNode(int index)
        {
            if (index == startNode)
            {
                return;
            }

            startNode = index;
            AllocatePoints();
            visible = false;
            animating = false;
            line.enabled = false;
            SetMarkers(false);
        }

        public Vector3 GetTipPosition()
        {
            float total = 0f;

            for (int i = 1; i < points.Length; i++)
            {
                total += Vector3.Distance(points[i - 1], points[i]);
            }

            float remaining = total * Mathf.SmoothStep(0f, 1f, growth);

            for (int i = 1; i < points.Length; i++)
            {
                float length = Vector3.Distance(points[i - 1], points[i]);

                if (remaining <= length)
                {
                    return Vector3.Lerp(points[i - 1], points[i], length > 0f ? remaining / length : 0f);
                }

                remaining -= length;
            }

            return points[points.Length - 1];
        }

        private void AllocatePoints()
        {
            points = new Vector3[(EndNode - startNode + 1) * pointsPerLink + 1];
            line.positionCount = points.Length;
        }

        private float BuildPath(bool reversed)
        {
            int lastIndex = EndNode;
            int links = lastIndex - startNode;
            firstNodePosition = nodes[reversed ? lastIndex : startNode].position;
            WriteLink(0, viewer.position + Vector3.up * originHeight, firstNodePosition);

            for (int i = 0; i < links; i++)
            {
                Vector3 start = nodes[reversed ? lastIndex - i : startNode + i].position;
                Vector3 end = nodes[reversed ? lastIndex - i - 1 : startNode + i + 1].position;
                WriteLink((i + 1) * pointsPerLink, start, end);
            }

            points[points.Length - 1] = nodes[reversed ? startNode : lastIndex].position;
            line.SetPositions(points);

            float firstLink = 0f;
            float total = 0f;

            for (int i = 1; i < points.Length; i++)
            {
                total += Vector3.Distance(points[i - 1], points[i]);

                if (i == pointsPerLink)
                {
                    firstLink = total;
                }
            }

            firstLinkShare = total > 0f ? firstLink / total : 1f;
            return total;
        }

        private void WriteLink(int index, Vector3 start, Vector3 end)
        {
            Vector3 control = (start + end) * 0.5f + Vector3.up * (Vector3.Distance(start, end) * arcHeight * 2f);

            for (int j = 0; j < pointsPerLink; j++)
            {
                float t = j / (float)pointsPerLink;
                float inverse = 1f - t;
                points[index + j] = inverse * inverse * start + 2f * inverse * t * control + t * t * end;
            }
        }

        private void SetMarkers(bool value)
        {
            int last = EndNode;

            for (int i = 0; i < nodeMarkers.Length; i++)
            {
                nodeMarkers[i].SetActive(value && i >= startNode && i <= last);
            }
        }

        private void Apply()
        {
            line.GetPropertyBlock(block);
            block.SetFloat(RevealId, Mathf.SmoothStep(0f, 1f, growth));
            block.SetFloat(FadeId, fade);
            line.SetPropertyBlock(block);
        }
    }
}
