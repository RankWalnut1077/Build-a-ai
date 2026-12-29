#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BuildAAi.Editor
{
    /// <summary>Checks project wiring before a desktop build. It does not replace runtime QA.</summary>
    public sealed class BuildAAiProjectValidator : IPreprocessBuildWithReport
    {
        private const string RequiredScene = "Assets/_Game/Scenes/Game/Prototype.unity";
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            ValidateOrThrow();
        }

        [MenuItem("Build a Ai/Validate Project")]
        public static void ValidateFromMenu()
        {
            var issues = CollectIssues();
            if (issues.Count == 0)
            {
                Debug.Log("[Build a Ai] Project preflight passed. This does not mean the game has passed runtime tests.");
                EditorUtility.DisplayDialog("Build a Ai", "Project preflight passed. Runtime and platform tests are still required.", "OK");
                return;
            }

            foreach (string issue in issues) Debug.LogError("[Build a Ai] " + issue);
            EditorUtility.DisplayDialog("Build a Ai", "Found " + issues.Count + " issue(s). See the Unity Console.", "OK");
        }

        private static void ValidateOrThrow()
        {
            List<string> issues = CollectIssues();
            if (issues.Count == 0) return;
            throw new BuildFailedException("Build a Ai preflight failed:\n- " + string.Join("\n- ", issues));
        }

        private static List<string> CollectIssues()
        {
            var issues = new List<string>();
            if (!File.Exists(RequiredScene))
                issues.Add("Required game scene is missing: " + RequiredScene);

            bool sceneEnabled = false;
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
                if (scene.enabled && scene.path == RequiredScene) sceneEnabled = true;
            if (!sceneEnabled)
                issues.Add("Prototype scene is not enabled in File > Build Profiles / Build Settings.");

            if (string.IsNullOrWhiteSpace(PlayerSettings.productName) ||
                PlayerSettings.productName != "Build a Ai")
                issues.Add("Player Settings > Product Name must be exactly 'Build a Ai'.");

            if (PlayerSettings.companyName == "DefaultCompany")
                issues.Add("Set a real publisher/company label in Player Settings before release.");

            if (PlayerSettings.defaultScreenWidth < 1280 || PlayerSettings.defaultScreenHeight < 720)
                issues.Add("Default desktop resolution should be at least 1280x720.");

            return issues;
        }
    }
}
#endif
