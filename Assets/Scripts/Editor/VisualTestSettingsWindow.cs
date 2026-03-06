#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BlackLedger.Editor
{
    public sealed class VisualTestSettingsWindow : EditorWindow
    {
        private VisualTestSettingsStore.SettingsData settings;

        [MenuItem("Tools/Black Ledger/Visual Tests/Settings")]
        public static void OpenWindow()
        {
            VisualTestSettingsWindow window = GetWindow<VisualTestSettingsWindow>("Visual Test Settings");
            window.minSize = new Vector2(640f, 220f);
            window.Show();
        }

        private void OnEnable()
        {
            settings = VisualTestSettingsStore.Load();
        }

        private void OnGUI()
        {
            if (settings == null)
            {
                settings = VisualTestSettingsStore.Load();
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Black Ledger Visual Test Settings", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Set Unity Editor Path once to enable automatic WebGL builds for Playwright without environment variables.",
                MessageType.Info);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Unity Editor Binary", EditorStyles.label);
            settings.unityEditorPath = EditorGUILayout.TextField(settings.unityEditorPath ?? string.Empty);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Browse...", GUILayout.Width(120f)))
            {
                string chosen = EditorUtility.OpenFilePanel("Select Unity Editor executable", "/Applications/Unity/Hub/Editor", string.Empty);
                if (!string.IsNullOrWhiteSpace(chosen))
                {
                    settings.unityEditorPath = chosen;
                }
            }

            if (GUILayout.Button("Auto-Detect", GUILayout.Width(120f)))
            {
                string detected = VisualTestSettingsStore.TryAutoDetectUnityBinary();
                if (!string.IsNullOrWhiteSpace(detected))
                {
                    settings.unityEditorPath = detected;
                }
                else
                {
                    EditorUtility.DisplayDialog(
                        "Auto-Detect Failed",
                        "Could not detect Unity automatically. Use Browse to set it manually.",
                        "OK");
                }
            }

            if (GUILayout.Button("Clear", GUILayout.Width(120f)))
            {
                settings.unityEditorPath = string.Empty;
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(8f);
            bool valid = VisualTestSettingsStore.IsValidUnityBinaryPath(settings.unityEditorPath);
            EditorGUILayout.HelpBox(
                valid
                    ? "Unity path looks valid."
                    : "Unity path is not valid yet. Use Browse or Auto-Detect.",
                valid ? MessageType.Info : MessageType.Warning);

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Automation Defaults", EditorStyles.boldLabel);
            settings.preferFastWebGlBuild = EditorGUILayout.ToggleLeft(
                "Prefer Fast WebGL Build Mode (strips heavy shader variants for visual tests)",
                settings.preferFastWebGlBuild);
            settings.preferHubOnlyOneClick = EditorGUILayout.ToggleLeft(
                "One-click run defaults to Hub-only test",
                settings.preferHubOnlyOneClick);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Stored at:", EditorStyles.miniLabel);
            EditorGUILayout.SelectableLabel(VisualTestSettingsStore.AbsoluteSettingsPath, GUILayout.Height(34f));

            EditorGUILayout.Space(10f);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Save Settings", GUILayout.Height(28f)))
            {
                VisualTestSettingsStore.Save(settings);
                EditorUtility.DisplayDialog("Saved", "Visual test settings saved.", "OK");
            }

            if (GUILayout.Button("Open Preflight", GUILayout.Height(28f)))
            {
                VisualTestPreflightWindow.OpenWindow();
            }

            EditorGUILayout.EndHorizontal();
        }
    }
}
#endif
