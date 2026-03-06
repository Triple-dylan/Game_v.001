#if UNITY_EDITOR
using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BlackLedger.Editor
{
    public static class VisualTestRunnerEditor
    {
        private static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        private static string ReportPath => Path.Combine(ProjectRoot, "artifacts", "playwright", "report", "index.html");

        [MenuItem("Tools/Black Ledger/Visual Tests/Run Visual Tests (One Click)")]
        public static void RunVisualTests()
        {
            VisualTestSettingsStore.SettingsData settings = VisualTestSettingsStore.Load();
            bool hubOnly = settings.preferHubOnlyOneClick;
            bool fastBuild = settings.preferFastWebGlBuild;

            if (hubOnly)
            {
                RunVisualCommand("Run Visual Tests (Hub Quick)", "npm run visual:test:hub", fastBuild, hubOnlyBuild: true);
                return;
            }

            RunVisualCommand("Run Visual Tests (Full)", "npm run visual:test", fastBuild, hubOnlyBuild: false);
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Run Visual Tests (Full Suite)")]
        public static void RunVisualTestsFull()
        {
            VisualTestSettingsStore.SettingsData settings = VisualTestSettingsStore.Load();
            RunVisualCommand("Run Visual Tests (Full)", "npm run visual:test", settings.preferFastWebGlBuild, hubOnlyBuild: false);
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Run Visual Tests (Hub Quick One Click)")]
        public static void RunVisualTestsHubQuick()
        {
            VisualTestSettingsStore.SettingsData settings = VisualTestSettingsStore.Load();
            RunVisualCommand("Run Visual Tests (Hub Quick)", "npm run visual:test:hub", settings.preferFastWebGlBuild, hubOnlyBuild: true);
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Update Screenshot Baselines")]
        public static void UpdateVisualBaselines()
        {
            VisualTestSettingsStore.SettingsData settings = VisualTestSettingsStore.Load();
            RunVisualCommand("Update Visual Baselines", "npm run visual:baseline", settings.preferFastWebGlBuild, hubOnlyBuild: false);
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Run Hub Visual Test")]
        public static void RunHubVisualTest()
        {
            VisualTestSettingsStore.SettingsData settings = VisualTestSettingsStore.Load();
            RunVisualCommand("Run Hub Visual Test", "npm run visual:test:hub", settings.preferFastWebGlBuild, hubOnlyBuild: true);
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Run Combat Visual Test")]
        public static void RunCombatVisualTest()
        {
            VisualTestSettingsStore.SettingsData settings = VisualTestSettingsStore.Load();
            RunVisualCommand("Run Combat Visual Test", "npm run visual:test:combat", settings.preferFastWebGlBuild, hubOnlyBuild: false);
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Run Doctor")]
        public static void RunVisualDoctor()
        {
            bool success = RunCommandSequence(new[] { "npm run visual:doctor" }, "Visual Doctor");
            if (success)
            {
                EditorUtility.DisplayDialog("Visual Doctor", "Doctor check passed.", "OK");
            }
        }

        [MenuItem("Tools/Black Ledger/Visual Tests/Open Latest Report")]
        public static void OpenVisualReport()
        {
            if (!File.Exists(ReportPath))
            {
                EditorUtility.DisplayDialog(
                    "No Report Found",
                    "Run visual tests first. Expected report:\n" + ReportPath,
                    "OK");
                return;
            }

            EditorUtility.RevealInFinder(ReportPath);
            Application.OpenURL("file://" + ReportPath);
        }

        private static void RunVisualCommand(string title, string finalCommand, bool fastBuild, bool hubOnlyBuild)
        {
            if (!EnsureWebGlBuildExists(fastBuild, hubOnlyBuild))
            {
                return;
            }

            bool success = RunCommandSequence(new[]
            {
                "npm run visual:doctor",
                "npm run visual:deps",
                finalCommand,
            }, title);

            if (!success)
            {
                EditorUtility.DisplayDialog(
                    "Visual Tests Failed",
                    "One or more steps failed. Check Unity Console for details.",
                    "OK");
                return;
            }

            OpenVisualReport();
        }

        private static bool EnsureWebGlBuildExists(bool fastBuild, bool hubOnlyBuild)
        {
            string webglIndex = Path.Combine(ProjectRoot, "Build", "WebGL", "index.html");
            if (File.Exists(webglIndex))
            {
                return true;
            }

            bool shouldBuildNow = EditorUtility.DisplayDialog(
                "WebGL Build Required",
                "Build missing at Build/WebGL/index.html.\n\nBuild now automatically?",
                "Build Now",
                "Cancel");

            if (!shouldBuildNow)
            {
                return false;
            }

            bool buildSuccess = WebGlBuildAutomation.BuildWebGlForVisualTests(fastBuild, hubOnlyBuild);
            if (!buildSuccess)
            {
                return false;
            }

            return File.Exists(webglIndex);
        }

        private static bool RunCommandSequence(string[] commands, string title)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                float progress = (i + 1f) / commands.Length;
                string command = commands[i];
                EditorUtility.DisplayProgressBar(title, command, progress);

                int exitCode = RunShellCommand(command, out string output);
                if (!string.IsNullOrWhiteSpace(output))
                {
                    UnityEngine.Debug.Log($"[VisualTests] {command}\n{output}");
                }

                if (exitCode == 0)
                {
                    continue;
                }

                UnityEngine.Debug.LogError($"[VisualTests] Command failed (exit {exitCode}): {command}");
                EditorUtility.ClearProgressBar();
                return false;
            }

            EditorUtility.ClearProgressBar();
            return true;
        }

        private static int RunShellCommand(string command, out string output)
        {
            ProcessStartInfo info;

            if (Application.platform == RuntimePlatform.WindowsEditor)
            {
                info = new ProcessStartInfo("cmd.exe", "/c " + command);
            }
            else
            {
                info = new ProcessStartInfo("/bin/zsh", "-lc \"" + command.Replace("\"", "\\\"") + "\"");
            }

            info.WorkingDirectory = ProjectRoot;
            info.RedirectStandardOutput = true;
            info.RedirectStandardError = true;
            info.UseShellExecute = false;
            info.CreateNoWindow = true;

            using Process process = Process.Start(info);
            if (process == null)
            {
                output = "Failed to start process.";
                return 1;
            }

            string stdOut = process.StandardOutput.ReadToEnd();
            string stdErr = process.StandardError.ReadToEnd();
            process.WaitForExit();

            output = (stdOut + Environment.NewLine + stdErr).Trim();
            return process.ExitCode;
        }
    }
}
#endif
