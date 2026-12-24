#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BuildAAi.Editor
{
    /// <summary>
    /// Reproducible local Windows/Linux build entry points.
    /// Steam upload is deliberately separate: it requires the developer's Steamworks account and SteamPipe credentials.
    /// </summary>
    public static class BuildAAiBuildPipeline
    {
        private const string ProductName = "Build a Ai";
        private const string ScenePath = "Assets/_Game/Scenes/Game/Prototype.unity";
        private const string OutputRoot = "Builds/Steam";

        [MenuItem("Build a Ai/Build Windows 64-bit")]
        public static void BuildWindows()
        {
            Build(BuildTarget.StandaloneWindows64, Path.Combine(OutputRoot, "Windows", "Build a Ai.exe"));
        }

        [MenuItem("Build a Ai/Build Linux 64-bit")]
        public static void BuildLinux()
        {
            Build(BuildTarget.StandaloneLinux64, Path.Combine(OutputRoot, "Linux", "Build a Ai.x86_64"));
        }

        [MenuItem("Build a Ai/Build Windows + Linux")]
        public static void BuildBoth()
        {
            BuildWindows();
            BuildLinux();
        }

        private static void Build(BuildTarget target, string executablePath)
        {
            if (!File.Exists(ScenePath))
                throw new BuildFailedException("Build a Ai scene is missing: " + ScenePath);

            string directory = Path.GetDirectoryName(executablePath);
            if (string.IsNullOrEmpty(directory))
                throw new BuildFailedException("Invalid build output path.");

            Directory.CreateDirectory(directory);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = executablePath,
                target = target,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException(
                    target + " build failed: " + report.summary.totalErrors + " error(s), " +
                    report.summary.totalWarnings + " warning(s).");

            Debug.Log("Build a Ai " + target + " build completed: " +
                      Path.GetFullPath(executablePath) + " (" +
                      report.summary.totalSize / (1024 * 1024) + " MB)");
        }
    }
}
#endif
