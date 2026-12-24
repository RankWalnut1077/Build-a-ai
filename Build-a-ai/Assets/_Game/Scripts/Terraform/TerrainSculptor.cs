using UnityEngine;

namespace BuildAAi.World
{
    /// <summary>Soft, bounded mesh-based terrain editing inside the starter building plot.</summary>
    public sealed class TerrainSculptor : MonoBehaviour
    {
        [SerializeField] private float radius = 4f;
        [SerializeField] private float strength = 1.8f;
        private MeshFilter filter;
        private MeshCollider meshCollider;
        private Mesh mesh;
        private Vector3[] original;
        private Vector3[] vertices;
        private bool unlocked;
        private int mode;

        public bool Unlocked => unlocked;

        private void Awake()
        {
            filter = GetComponent<MeshFilter>();
            meshCollider = GetComponent<MeshCollider>();
            if (filter == null || filter.sharedMesh == null) return;
            mesh = Instantiate(filter.sharedMesh);
            mesh.name = "Editable island terrain";
            filter.sharedMesh = mesh;
            original = mesh.vertices;
            vertices = mesh.vertices;
            if (meshCollider != null) meshCollider.sharedMesh = mesh;
        }

        public void Unlock() => unlocked = true;

        private void Update()
        {
            if (!unlocked) return;
            if (Input.GetKeyDown(KeyCode.R)) mode = (mode + 1) % 4;
            if (Input.GetKeyDown(KeyCode.Minus)) radius = Mathf.Max(2f, radius - 1f);
            if (Input.GetKeyDown(KeyCode.Equals)) radius = Mathf.Min(10f, radius + 1f);
            if (Input.GetMouseButton(0) && Camera.main != null &&
                Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit, 30f) &&
                hit.collider == meshCollider)
                Sculpt(hit.point);
        }

        private void Sculpt(Vector3 worldPoint)
        {
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            if (Mathf.Abs(local.x) > 25f || Mathf.Abs(local.z) > 25f) return;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 v = vertices[i];
                float distance = Vector2.Distance(new Vector2(v.x, v.z), new Vector2(local.x, local.z));
                if (distance > radius) continue;
                float falloff = 1f - distance / radius;
                falloff = falloff * falloff * (3f - 2f * falloff);
                float delta = strength * Time.deltaTime * falloff;
                float baseline = original[i].y;
                switch (mode)
                {
                    case 0: v.y = Mathf.Lerp(v.y, local.y, Mathf.Clamp01(delta)); break;
                    case 1: v.y += delta; break;
                    case 2: v.y -= delta; break;
                    case 3: v.y = Mathf.Lerp(v.y, local.y, Mathf.Clamp01(delta * 0.45f)); break;
                }
                v.y = Mathf.Clamp(v.y, baseline - 5f, baseline + 5f);
                vertices[i] = v;
            }
            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (meshCollider != null) { meshCollider.sharedMesh = null; meshCollider.sharedMesh = mesh; }
        }

        public float[] ExportHeights()
        {
            if (vertices == null) return new float[0];
            float[] heights = new float[vertices.Length];
            for (int i = 0; i < vertices.Length; i++) heights[i] = vertices[i].y;
            return heights;
        }

        public void ImportHeights(float[] heights)
        {
            if (vertices == null || heights == null || heights.Length != vertices.Length) return;
            for (int i = 0; i < vertices.Length; i++)
                vertices[i].y = Mathf.Clamp(heights[i], original[i].y - 5f, original[i].y + 5f);
            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (meshCollider != null) { meshCollider.sharedMesh = null; meshCollider.sharedMesh = mesh; }
        }
    }
}