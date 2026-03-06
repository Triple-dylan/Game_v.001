#if UNITY_EDITOR
using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BlackLedger.Editor
{
    public static class VisualTestSettingsStore
    {
        [Serializable]
        public sealed class SettingsData
        {
            public string unityEditorPath = string.Empty;
            public bool preferFastWebGlBuild = true;
            public bool preferHubOnlyOneClick = true;
        }

        public const string RelativeSettingsPath = "ProjectSettings/BlackLedgerVisualTests.json";

        public static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        public static string AbsoluteSettingsPath => Path.Combine(ProjectRoot, RelativeSettingsPath);

        public static SettingsData Load()
        {
            if (!File.Exists(AbsoluteSettingsPath))
            {
                return new SettingsData();
            }

            try
            {
                string json = File.ReadAllText(AbsoluteSettingsPath);
                SettingsData parsed = JsonUtility.FromJson<SettingsData>(json);
                if (parsed == null)
                {
                    return new SettingsData();
                }

                if (!json.Contains("preferFastWebGlBuild", StringComparison.Ordinal))
                {
                    parsed.preferFastWebGlBuild = true;
                }

                if (!json.Contains("preferHubOnlyOneClick", StringComparison.Ordinal))
                {
                    parsed.preferHubOnlyOneClick = true;
                }

                return parsed;
            }
            catch
            {
                return new SettingsData();
            }
        }

        public static void Save(SettingsData data)
        {
            SettingsData payload = data ?? new SettingsData();
            string folder = Path.GetDirectoryName(AbsoluteSettingsPath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(AbsoluteSettingsPath, JsonUtility.ToJson(payload, true));
            AssetDatabase.Refresh();
        }

        public static bool IsValidUnityBinaryPath(string path)
        {
            return !string.IsNullOrWhiteSpace(path) && File.Exists(path);
        }

        public static string ResolveUnityBinaryPath(out string source)
        {
            string fromEnv = Environment.GetEnvironmentVariable("UNITY_EDITOR_PATH");
            if (IsValidUnityBinaryPath(fromEnv))
            {
                source = "ENV";
                return fromEnv;
            }

            SettingsData settings = Load();
            if (IsValidUnityBinaryPath(settings.unityEditorPath))
            {
                source = "Settings";
                return settings.unityEditorPath;
            }

            string autoDetected = TryAutoDetectUnityBinary();
            if (IsValidUnityBinaryPath(autoDetected))
            {
                source = "Auto";
                return autoDetected;
            }

            source = "None";
            return string.Empty;
        }

        public static string TryAutoDetectUnityBinary()
        {
            string preferredVersion = GetProjectUnityVersion();
            string fromHub = TryFindUnityInHub(preferredVersion);
            if (IsValidUnityBinaryPath(fromHub))
            {
                return fromHub;
            }

            string fromPath = TryFindCommandPath();
            if (IsValidUnityBinaryPath(fromPath))
            {
                return fromPath;
            }

            return string.Empty;
        }

        private static string TryFindCommandPath()
        {
            try
            {
                ProcessStartInfo info;
                if (Application.platform == RuntimePlatform.WindowsEditor)
                {
                    info = new ProcessStartInfo("cmd.exe", "/c where Unity");
                }
                else
                {
                    info = new ProcessStartInfo("/bin/zsh", "-lc \"command -v unity || command -v Unity || true\"");
                }

                info.RedirectStandardOutput = true;
                info.RedirectStandardError = true;
                info.UseShellExecute = false;
                info.CreateNoWindow = true;

                using Process process = Process.Start(info);
                if (process == null)
                {
                    return string.Empty;
                }

                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < lines.Length; i++)
                {
                    string candidate = lines[i].Trim();
                    if (IsValidUnityBinaryPath(candidate))
                    {
                        return candidate;
                    }
                }
            }
            catch
            {
                return string.Empty;
            }

            return string.Empty;
        }

        private static string TryFindUnityInHub(string preferredVersion)
        {
            if (Application.platform == RuntimePlatform.WindowsEditor)
            {
                return string.Empty;
            }

            string hubRoot = "/Applications/Unity/Hub/Editor";
            if (!Directory.Exists(hubRoot))
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(preferredVersion))
            {
                string exact = Path.Combine(hubRoot, preferredVersion, "Unity.app", "Contents", "MacOS", "Unity");
                if (IsValidUnityBinaryPath(exact))
                {
                    return exact;
                }
            }

            string[] directories = Directory.GetDirectories(hubRoot);
            Array.Sort(directories, StringComparer.OrdinalIgnoreCase);
            Array.Reverse(directories);

            string preferredMajor = string.Empty;
            if (!string.IsNullOrWhiteSpace(preferredVersion))
            {
                string[] split = preferredVersion.Split('.');
                if (split.Length > 0)
                {
                    preferredMajor = split[0];
                }
            }

            for (int i = 0; i < directories.Length; i++)
            {
                string dirName = Path.GetFileName(directories[i]);
                if (!string.IsNullOrWhiteSpace(preferredMajor) && !dirName.StartsWith(preferredMajor + ".", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string candidate = Path.Combine(directories[i], "Unity.app", "Contents", "MacOS", "Unity");
                if (IsValidUnityBinaryPath(candidate))
                {
                    return candidate;
                }
            }

            for (int i = 0; i < directories.Length; i++)
            {
                string candidate = Path.Combine(directories[i], "Unity.app", "Contents", "MacOS", "Unity");
                if (IsValidUnityBinaryPath(candidate))
                {
                    return candidate;
                }
            }

            return string.Empty;
        }

        private static string GetProjectUnityVersion()
        {
            string versionFile = Path.Combine(ProjectRoot, "ProjectSettings", "ProjectVersion.txt");
            if (!File.Exists(versionFile))
            {
                return string.Empty;
            }

            string[] lines = File.ReadAllLines(versionFile);
            for (int i = 0; i < lines.Length; i++)
            {
                const string key = "m_EditorVersion:";
                if (!lines[i].StartsWith(key, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                return lines[i].Substring(key.Length).Trim();
            }

            return string.Empty;
        }
    }
}
#endif
