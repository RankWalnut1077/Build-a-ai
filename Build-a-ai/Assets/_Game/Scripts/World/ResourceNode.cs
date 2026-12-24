using UnityEngine;

namespace BuildAAi.World
{
    public enum ResourceKind { Wood, Stone, Iron, Copper, Silicon }

    public sealed class ResourceNode : MonoBehaviour
    {
        [SerializeField] private ResourceKind resource = ResourceKind.Wood;
        [SerializeField] private int amount = 5;
        [SerializeField] private float respawnSeconds = 300f;
        private Renderer[] renderers;
        private Collider[] colliders;
        private float respawnAt = -1f;
        private int remaining;

        public ResourceKind Resource => resource;
        public int Remaining => remaining;

        public void Configure(ResourceKind kind, int quantity, float respawn)
        {
            resource = kind;
            amount = Mathf.Max(1, quantity);
            respawnSeconds = Mathf.Max(10f, respawn);
            remaining = amount;
            renderers = GetComponentsInChildren<Renderer>();
            colliders = GetComponentsInChildren<Collider>();
        }

        public int Harvest(int requested)
        {
            if (remaining <= 0) return 0;
            int taken = Mathf.Min(Mathf.Max(1, requested), remaining);
            remaining -= taken;
            if (remaining == 0)
            {
                respawnAt = Time.time + respawnSeconds;
                SetVisible(false);
            }
            return taken;
        }

        private void Update()
        {
            if (remaining == 0 && respawnAt > 0f && Time.time >= respawnAt)
            {
                remaining = amount;
                respawnAt = -1f;
                SetVisible(true);
            }
        }

        private void SetVisible(bool visible)
        {
            if (renderers == null) renderers = GetComponentsInChildren<Renderer>();
            if (colliders == null) colliders = GetComponentsInChildren<Collider>();
            foreach (var item in renderers) if (item != null) item.enabled = visible;
            foreach (var item in colliders) if (item != null) item.enabled = visible;
        }
    }
}