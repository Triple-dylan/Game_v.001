#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace BlackLedger.Editor
{
    public static class QuickPlayEditor
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu_BlackLedger.unity";
        private const string HubScenePath = "Assets/Scenes/Hub_Undercathedral.unity";
        private const string CombatScenePath = "Assets/Scenes/Combat_Sandbox.unity";

        [MenuItem("Tools/Black Ledger/Play MVP")]
        public static void PlayMvp()
        {
            if (!ValidateMvpAssets(out List<string> missing))
            {
                string message = "Missing required MVP assets:\n\n" + string.Join("\n", missing) +
                    "\n\nRebuild scenes and try again?";
                bool rebuild = EditorUtility.DisplayDialog("Black Ledger MVP Validation", message, "Rebuild MVP Scenes", "Cancel");
                if (!rebuild)
                {
                    return;
                }

                ProjectBootstrapEditor.BootstrapVerticalSliceSilent();
                if (!ValidateMvpAssets(out missing))
                {
                    EditorUtility.DisplayDialog(
                        "Black Ledger MVP Validation",
                        "Rebuild completed but required files are still missing.",
                        "OK");
                    return;
                }
            }

            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            EditorSceneManager.OpenScene(MainMenuScenePath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/Black Ledger/Bootstrap + Open Main Menu")]
        public static void BootstrapAndOpenMainMenu()
        {
            ProjectBootstrapEditor.BootstrapVerticalSliceSilent();
            EditorSceneManager.OpenScene(MainMenuScenePath);
            EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(MainMenuScenePath));
        }

        private static bool ValidateMvpAssets(out List<string> missing)
        {
            missing = new List<string>();
            ValidatePath(MainMenuScenePath, missing);
            ValidatePath(HubScenePath, missing);
            ValidatePath(CombatScenePath, missing);
            ValidatePath("Assets/ScriptableObjects/GameConfig.asset", missing);
            ValidatePath("Assets/Prefabs/UI/CombatCard.prefab", missing);
            return missing.Count == 0;
        }

        private static void ValidatePath(string path, ICollection<string> missing)
        {
            if (!File.Exists(path))
            {
                missing.Add(path);
            }
        }
    }
}
#endif
