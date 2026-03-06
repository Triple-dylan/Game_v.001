#if UNITY_EDITOR
using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BlackLedger.Editor
{
    public sealed class VisualTestPreflightWindow : EditorWindow
    {
        private struct CheckResult
        {
            public string Name;
            public bool Pass;
            public string Detail;
        }

        private CheckResult unityCheck;
        private CheckResult npmCheck;
        private CheckResult webglCheck;
        private CheckResult baselineCheck;

        [MenuItem("Tools/Black Ledger/Visual Tests/Preflight Check")]
        public static void OpenWindow()
        {
            VisualTestPreflightWindow window = GetWindow<VisualTestPreflightWindow>("Visual Test Preflight");
            window.minSize = new Vector2(720f, 330f);
            window.Show();
        }

        private void OnEnable()
        {
            RefreshChecks();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Visual Test Preflight", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "One-screen readiness check for Unity path, npm, WebGL build, and screenshot baselines.",
                MessageType.Info);

            EditorGUILayout.Space(6f);
            DrawCheck(unityCheck);
            DrawCheck(npmCheck);
            DrawCheck(webglCheck);
            DrawCheck(baselineCheck);

            EditorGUILayout.Space(10f);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Refresh", GUILayout.Height(28f)))
            {
                RefreshChecks();
            }

            if (GUILayout.Button("Open Settings", GUILayout.Height(28f)))
            {
                VisualTestSettingsWindow.OpenWindow();
            }

            if (GUILayout.Button("Build WebGL Now", GUILayout.Height(28f)))
            {
                bool success = WebGlBuildAutomation.BuildWebGlForVisualTests(fastMode: false, hubOnly: false);
                if (!success)
                {
                    EditorUtility.DisplayDialog("Build Failed", "WebGL build failed. Check Console.", "OK");
                }

                RefreshChecks();
            }

            if (GUILayout.Button("Build WebGL Fast", GUILayout.Height(28f)))
            {
                bool success = WebGlBuildAutomation.BuildWebGlForVisualTests(fastMode: true, hubOnly: false);
                if (!success)
                {
                    EditorUtility.DisplayDialog("Build Failed", "Fast WebGL build failed. Check Console.", "OK");
                }

                RefreshChecks();
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Generate Baselines", GUILayout.Height(28f)))
            {
                VisualTestRunnerEditor.UpdateVisualBaselines();
                RefreshChecks();
            }

            if (GUILayout.Button("Run Hub Visual Test", GUILayout.Height(28f)))
            {
                VisualTestRunnerEditor.RunHubVisualTest();
            }

            if (GUILayout.Button("Run Hub Quick One Click", GUILayout.Height(28f)))
            {
                VisualTestRunnerEditor.RunVisualTestsHubQuick();
            }

            if (GUILayout.Button("Run Combat Visual Test", GUILayout.Height(28f)))
            {
                VisualTestRunnerEditor.RunCombatVisualTest();
            }

            EditorGUILayout.EndHorizontal();
        }

        private static void DrawCheck(CheckResult check)
        {
            string prefix = check.Pass ? "PASS" : "FAIL";
            MessageType type = check.Pass ? MessageType.Info : MessageType.Warning;
            EditorGUILayout.HelpBox($"{prefix} - {check.Name}\n{check.Detail}", type);
        }

        private void RefreshChecks()
        {
            unityCheck = EvaluateUnityPath();
            npmCheck = EvaluateNpm();
            webglCheck = EvaluateWebGlBuild();
            baselineCheck = EvaluateBaselines();
        }

        private static CheckResult EvaluateUnityPath()
        {
            string resolved = VisualTestSettingsStore.ResolveUnityBinaryPath(out string source);
            bool pass = VisualTestSettingsStore.IsValidUnityBinaryPath(resolved);

            return new CheckResult
            {
                Name = "Unity Editor Path",
                Pass = pass,
                Detail = pass
                    ? $"Resolved from {source}: {resolved}"
                    : "Not resolved. Open Settings and set Unity Editor Path.",
            };
        }

        private static CheckResult EvaluateNpm()
        {
            int exit = RunShell("npm -v", out string output);
            bool pass = exit == 0;

            return new CheckResult
            {
                Name = "npm Availability",
                Pass = pass,
                Detail = pass
                    ? $"Detected npm version: {output.Split('\n')[0].Trim()}"
                    : "npm not found or not executable. Install Node.js and reopen Unity.",
            };
        }

        private static CheckResult EvaluateWebGlBuild()
        {
            string indexPath = Path.Combine(VisualTestSettingsStore.ProjectRoot, "Build", "WebGL", "index.html");
            bool pass = File.Exists(indexPath);

            return new CheckResult
            {
                Name = "WebGL Build",
                Pass = pass,
                Detail = pass
                    ? $"Found: {indexPath}"
                    : "Missing Build/WebGL/index.html. Use Build WebGL Fast or Build WebGL Now.",
            };
        }

        private static CheckResult EvaluateBaselines()
        {
            string baselineRoot = Path.Combine(VisualTestSettingsStore.ProjectRoot, "tests", "playwright", "baselines");
            if (!Directory.Exists(baselineRoot))
            {
                return new CheckResult
                {
                    Name = "Screenshot Baselines",
                    Pass = false,
                    Detail = "Baseline folder missing. Generate baselines once.",
                };
            }

            string[] pngFiles = Directory.GetFiles(baselineRoot, "*.png", SearchOption.AllDirectories);
            bool hasHub = false;
            bool hasCombat = false;
            for (int i = 0; i < pngFiles.Length; i++)
            {
                string lower = pngFiles[i].ToLowerInvariant();
                if (lower.Contains("hub-idle"))
                {
                    hasHub = true;
                }

                if (lower.Contains("combat-idle"))
                {
                    hasCombat = true;
                }
            }

            bool pass = hasHub && hasCombat;
            string detail = pass
                ? $"Found hub + combat baselines ({pngFiles.Length} png files)."
                : "Missing hub/combat baseline snapshots. Run Generate Baselines.";

            return new CheckResult
            {
                Name = "Screenshot Baselines",
                Pass = pass,
                Detail = detail,
            };
        }

        private static int RunShell(string command, out string output)
        {
            try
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

                info.WorkingDirectory = VisualTestSettingsStore.ProjectRoot;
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
            catch (Exception ex)
            {
                output = ex.Message;
                return 1;
            }
        }
    }
}
#endif
