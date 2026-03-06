#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BlackLedger.Editor
{
    public static class WebGlBuildAutomation
    {
        private const string OutputRelativePath = "Build/WebGL";
        private const string HubScenePath = "Assets/Scenes/Hub_Undercathedral.unity";
        private const string CombatScenePath = "Assets/Scenes/Combat_Sandbox.unity";
        private const string FastBuildArg = "-blFastVisualBuild";
        private const string HubOnlyArg = "-blHubOnlyVisualBuild";

        [MenuItem("Tools/Black Ledger/Visual Tests/Build WebGL For Visual Tests")]
        public static void BuildWebGlForVisualTestsMenu()
        {
            bool success = BuildWebGlForVisualTests(fastMode: false, hubOnly: false);
            if (!success)
            {
                EditorUtility.DisplayDialog(
                    "WebGL Build Failed",
                    "WebGL build failed. Check Unity Console for details.",
                    "OK");
            }
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Build WebGL (Fast Visual Mode)")]
        public static void BuildWebGlForVisualTestsFastMenu()
        {
            bool success = BuildWebGlForVisualTests(fastMode: true, hubOnly: false);
            if (!success)
            {
                EditorUtility.DisplayDialog(
                    "WebGL Build Failed",
                    "Fast WebGL build failed. Check Unity Console for details.",
                    "OK");
            }
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Build WebGL (Fast Hub Only)")]
        public static void BuildWebGlForVisualTestsFastHubMenu()
        {
            bool success = BuildWebGlForVisualTests(fastMode: true, hubOnly: true);
            if (!success)
            {
                EditorUtility.DisplayDialog(
                    "WebGL Build Failed",
                    "Fast hub-only WebGL build failed. Check Unity Console for details.",
                    "OK");
            }
        }

        public static void BuildWebGlForVisualTestsBatch()
        {
            bool defaultFast = VisualTestSettingsStore.Load().preferFastWebGlBuild;
            bool fastMode = TryGetCommandLineBool(FastBuildArg, defaultFast);
            bool hubOnly = TryGetCommandLineBool(HubOnlyArg, false);

            bool success = BuildWebGlForVisualTests(fastMode, hubOnly);
            EditorApplication.Exit(success ? 0 : 1);
        }

        public static bool BuildWebGlForVisualTests()
        {
            bool defaultFast = VisualTestSettingsStore.Load().preferFastWebGlBuild;
            return BuildWebGlForVisualTests(defaultFast, hubOnly: false);
        }

        public static bool BuildWebGlForVisualTests(bool fastMode, bool hubOnly)
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string outputPath = Path.Combine(projectRoot, OutputRelativePath);
            Directory.CreateDirectory(outputPath);

            string[] scenes = ResolveScenesForBuild(hubOnly);
            if (scenes.Length == 0)
            {
                Debug.LogError("[WebGL Build] No scenes available for build.");
                return false;
            }

            BuildPlayerOptions options = new()
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
            };

            string modeText = fastMode
                ? (hubOnly ? "FAST HUB-ONLY" : "FAST")
                : "STANDARD";
            Debug.Log($"[WebGL Build] Building {scenes.Length} scene(s) to {outputPath} [{modeText}]");

            BuildReport report;
            using (VisualBuildContext.Push(fastMode, hubOnly))
            {
                report = BuildPipeline.BuildPlayer(options);
            }

            bool success = report.summary.result == BuildResult.Succeeded;

            if (success)
            {
                Debug.Log($"[WebGL Build] Success. Output: {Path.Combine(outputPath, "index.html")}");
                return true;
            }

            Debug.LogError($"[WebGL Build] Failed. Result: {report.summary.result}");
            return false;
        }

        private static bool TryGetCommandLineBool(string key, bool fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (!string.Equals(args[i], key, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (i + 1 >= args.Length)
                {
                    return true;
                }

                string value = args[i + 1];
                if (string.Equals(value, "1", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(value, "yes", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (string.Equals(value, "0", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(value, "no", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                return fallback;
            }

            return fallback;
        }

        private static string[] ResolveScenesForBuild(bool hubOnly)
        {
            return ResolveScenesForBuildInternal(allowBootstrap: true, hubOnly);
        }

        private static string[] ResolveScenesForBuildInternal(bool allowBootstrap, bool hubOnly)
        {
            List<string> scenes = new();
            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
            for (int i = 0; i < buildScenes.Length; i++)
            {
                if (hubOnly && !string.Equals(buildScenes[i].path, HubScenePath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (buildScenes[i].enabled && File.Exists(buildScenes[i].path))
                {
                    scenes.Add(buildScenes[i].path);
                }
            }

            if (scenes.Count > 0)
            {
                return scenes.ToArray();
            }

            if (File.Exists(HubScenePath))
            {
                scenes.Add(HubScenePath);
            }

            if (!hubOnly && File.Exists(CombatScenePath))
            {
                scenes.Add(CombatScenePath);
            }

            if (scenes.Count == 0 && allowBootstrap)
            {
                Debug.Log("[WebGL Build] No valid scenes found. Running silent bootstrap.");
                ProjectBootstrapEditor.BootstrapVerticalSliceSilent();
                return ResolveScenesForBuildInternal(allowBootstrap: false, hubOnly);
            }

            return scenes.ToArray();
        }
    }
}
#endif
