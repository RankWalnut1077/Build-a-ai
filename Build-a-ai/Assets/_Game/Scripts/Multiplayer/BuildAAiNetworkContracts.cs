using System;
using UnityEngine;

namespace BuildAAi.Multiplayer
{
    public enum BuildAAiSessionVisibility { Private, FriendsOnly, Public }

    [Serializable]
    public sealed class BuildAAiSessionInfo
    {
        public string sessionId;
        public string hostPlatform;
        public string gameVersion;
        public int currentPlayers;
        public int maxPlayers = 4;
        public BuildAAiSessionVisibility visibility = BuildAAiSessionVisibility.Private;
    }

    [Serializable]
    public sealed class PlayerStateMessage
    {
        public ulong networkPlayerId;
        public Vector3 position;
        public Quaternion rotation;
        public int selectedTool;
    }

    [Serializable]
    public sealed class WorldStateMessage
    {
        public string worldId;
        public int revision;
        public string gameVersion;
        public string jsonPayload;
    }

    /// <summary>
    /// Platform-neutral contracts shared by Windows and Linux clients.
    /// A transport must serialize these messages and validate gameVersion/revision.
    /// No transport is selected here: Steam lobby/P2P and NGO wiring still require
    /// Steamworks.NET plus a configured Unity Netcode transport and NetworkObjects.
    /// </summary>
    public interface IBuildAAiSessionProvider
    {
        bool IsReady { get; }
        event Action<BuildAAiSessionInfo> SessionCreated;
        event Action<string> SessionError;
        void CreateSession(BuildAAiSessionVisibility visibility, int maxPlayers);
        void JoinSession(string sessionId);
        void LeaveSession();
        void InviteFriends();
    }

    public static class BuildAAiNetworkCompatibility
    {
        public static bool CanJoin(string localVersion, string remoteVersion)
        {
            return !string.IsNullOrWhiteSpace(localVersion) &&
                   string.Equals(localVersion, remoteVersion, StringComparison.Ordinal);
        }
    }
}