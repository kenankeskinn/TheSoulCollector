using UnityEngine;

namespace TheSoulCollector.Gameplay
{
    public class PuppetRangeWall : MonoBehaviour
    {
        private static readonly int FocusPositionId = Shader.PropertyToID("_FocusPosition");
        private static readonly int RevealId = Shader.PropertyToID("_Reveal");

        [Header("Settings")]
        [SerializeField] private int segments = 72;
        [SerializeField] private float height = 3.5f;

        [Header("References")]
        [SerializeField] private MeshFilter meshFilter;
        [SerializeField] private MeshRenderer meshRenderer;

        private MaterialPropertyBlock block;
        private Mesh mesh;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            mesh = BuildMesh();
            meshFilter.sharedMesh = mesh;
            meshRenderer.enabled = false;
        }

        private void OnDestroy()
        {
            Destroy(mesh);
        }

        public void Show(Vector3 center, float radius)
        {
            transform.position = center;
            transform.localScale = new Vector3(radius, height, radius);
        }

        public void Hide()
        {
            meshRenderer.enabled = false;
        }

        public void SetProximity(Vector3 bodyPosition, float reveal)
        {
            bool visible = reveal > 0f;

            if (meshRenderer.enabled != visible)
            {
                meshRenderer.enabled = visible;
            }

            if (!visible)
            {
                return;
            }

            Vector3 position = transform.position;
            position.y = bodyPosition.y;
            transform.position = position;

            block.SetVector(FocusPositionId, bodyPosition);
            block.SetFloat(RevealId, reveal);
            meshRenderer.SetPropertyBlock(block);
        }

        private Mesh BuildMesh()
        {
            int columns = segments + 1;
            Vector3[] vertices = new Vector3[columns * 2];
            Vector2[] uvs = new Vector2[columns * 2];
            int[] triangles = new int[segments * 6];
            float step = Mathf.PI * 2f / segments;

            for (int i = 0; i < columns; i++)
            {
                float angle = i * step;
                Vector3 point = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float u = i / (float)segments;
                vertices[i * 2] = point;
                vertices[i * 2 + 1] = point + Vector3.up;
                uvs[i * 2] = new Vector2(u, 0f);
                uvs[i * 2 + 1] = new Vector2(u, 1f);
            }

            for (int i = 0; i < segments; i++)
            {
                int vertex = i * 2;
                int triangle = i * 6;
                triangles[triangle] = vertex;
                triangles[triangle + 1] = vertex + 1;
                triangles[triangle + 2] = vertex + 2;
                triangles[triangle + 3] = vertex + 2;
                triangles[triangle + 4] = vertex + 1;
                triangles[triangle + 5] = vertex + 3;
            }

            Mesh result = new Mesh { name = "PuppetRangeWall" };
            result.SetVertices(vertices);
            result.SetUVs(0, uvs);
            result.SetTriangles(triangles, 0);
            result.RecalculateBounds();
            return result;
        }
    }
}
