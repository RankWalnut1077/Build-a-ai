using System;
using System.IO;
using UnityEngine;

namespace BuildAAi.Save
{
    [Serializable]
    public sealed class SaveEnvelope
    {
        public int schemaVersion = 1;
        public string savedAtUtc;
        public string payloadJson;
    }

    /// <summary>
    /// Versioned JSON save helper. Writes to a temporary file first so an interrupted
    /// save is less likely to destroy the last valid save. Steam Cloud can mirror this
    /// file later through the ICloudSaveProvider interface.
    /// </summary>
    public static class BuildAAiSaveService
    {
        public const int CurrentSchemaVersion = 1;
        public static string SaveDirectory => Path.Combine(Application.persistentDataPath, "Saves");

        public static string GetPath(string slot)
        {
            string safeSlot = string.IsNullOrWhiteSpace(slot) ? "world-01" : slot.Trim();
            foreach (char invalid in Path.GetInvalidFileNameChars())
                safeSlot = safeSlot.Replace(invalid, '_');
            return Path.Combine(SaveDirectory, safeSlot + ".json");
        }

        public static bool Write<T>(string slot, T payload, out string error)
        {
            error = null;
            try
            {
                Directory.CreateDirectory(SaveDirectory);
                var envelope = new SaveEnvelope
                {
                    schemaVersion = CurrentSchemaVersion,
                    savedAtUtc = DateTime.UtcNow.ToString("O"),
                    payloadJson = JsonUtility.ToJson(payload)
                };
                string path = GetPath(slot);
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(envelope, true));
                if (File.Exists(path))
                {
                    string backup = path + ".bak";
                    File.Copy(path, backup, true);
                    File.Delete(path);
                }
                File.Move(temp, path);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Debug.LogError("Build a Ai save failed: " + ex);
                return false;
            }
        }

        public static bool TryRead<T>(string slot, out T payload, out string error)
        {
            payload = default;
            error = null;
            string path = GetPath(slot);
            try
            {
                if (!File.Exists(path)) return false;
                var envelope = JsonUtility.FromJson<SaveEnvelope>(File.ReadAllText(path));
                if (envelope == null || envelope.schemaVersion > CurrentSchemaVersion)
                {
                    error = "Save version is newer than this game version.";
                    return false;
                }
                payload = JsonUtility.FromJson<T>(envelope.payloadJson);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Debug.LogWarning("Build a Ai save could not be read: " + ex.Message);
                return false;
            }
        }
    }

    public interface ICloudSaveProvider
    {
        bool IsAvailable { get; }
        bool Upload(string remoteName, byte[] contents, out string error);
        bool TryDownload(string remoteName, out byte[] contents, out string error);
    }
}