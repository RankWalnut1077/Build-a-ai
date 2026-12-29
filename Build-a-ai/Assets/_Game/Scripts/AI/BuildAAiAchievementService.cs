using System;
using System.Collections.Generic;
using UnityEngine;

namespace BuildAAi.AI
{
    [Serializable]
    public sealed class AchievementProgress
    {
        public string id;
        public bool unlocked;
        public string unlockedAtUtc;
    }

    /// <summary>
    /// Local achievement progress and a provider hook for Steam achievements.
    /// The local tracker is usable offline; Steam publication needs the Steamworks adapter
    /// and matching API names configured in the Steamworks partner portal.
    /// </summary>
    public sealed class BuildAAiAchievementService : MonoBehaviour
    {
        public static BuildAAiAchievementService Instance { get; private set; }
        private readonly Dictionary<string, AchievementProgress> progress = new Dictionary<string, AchievementProgress>();
        public event Action<string> AchievementUnlocked;

        private const string SaveKey = "BuildAAi.Achievements.v1";
        private static readonly string[] KnownIds =
        {
            "FIRST_RESOURCE", "FIRST_WORKBENCH", "FIRST_SERVER", "FIRST_HOUSE", "FIRST_TERRAFORM"
        };

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public bool IsUnlocked(string id) =>
            !string.IsNullOrEmpty(id) && progress.TryGetValue(id, out var item) && item.unlocked;

        public void Unlock(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || IsUnlocked(id)) return;
            if (Array.IndexOf(KnownIds, id) < 0)
                Debug.LogWarning("Unknown Build a Ai achievement ID: " + id);

            progress[id] = new AchievementProgress
            {
                id = id,
                unlocked = true,
                unlockedAtUtc = DateTime.UtcNow.ToString("O")
            };
            Save();
            AchievementUnlocked?.Invoke(id);
            SteamAchievementBridge.TryUnlock(id);
        }

        private void Save()
        {
            var wrapper = new AchievementList();
            foreach (var item in progress.Values) wrapper.items.Add(item);
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(wrapper));
            PlayerPrefs.Save();
        }

        private void Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, "");
            if (string.IsNullOrEmpty(json)) return;
            var wrapper = JsonUtility.FromJson<AchievementList>(json);
            if (wrapper?.items == null) return;
            foreach (var item in wrapper.items)
                if (item != null && !string.IsNullOrEmpty(item.id)) progress[item.id] = item;
        }

        [Serializable]
        private sealed class AchievementList { public List<AchievementProgress> items = new List<AchievementProgress>(); }
    }

    public static class SteamAchievementBridge
    {
        // Set this to true only after SteamAPI.Init() succeeds in the Steam bootstrap.
        public static bool IsInitialized { get; set; }

        public static void TryUnlock(string apiName)
        {
#if STEAMWORKS_NET
            if (IsInitialized)
            {
                Steamworks.SteamUserStats.SetAchievement(apiName);
                Steamworks.SteamUserStats.StoreStats();
            }
#else
            // Offline/local builds intentionally keep achievements local until Steamworks.NET is installed.
#endif
        }
    }
}