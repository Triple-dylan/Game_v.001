using BlackLedger.Data;
using BlackLedger.Hub;
using BlackLedger.UI;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackLedger.Systems
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const string HubSceneName = "Hub_Undercathedral";
        private const string CombatSceneName = "Combat_Sandbox";
        private const string MainMenuSceneName = "MainMenu_BlackLedger";

        [SerializeField] private GameConfigSO gameConfig;

        private static GameBootstrap instance;
        private SaveDataV1 activeSave;

        public static GameBootstrap Instance => instance;
        public static GameServices Services { get; private set; }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            if (gameConfig == null)
            {
                gameConfig = ScriptableObject.CreateInstance<GameConfigSO>();
            }

            AlignmentService alignment = new(
                gameConfig.minAlignment,
                gameConfig.maxAlignment,
                gameConfig.radiantThreshold,
                gameConfig.profaneThreshold);

            FlagService flags = new();
            InventoryService inventory = new();
            CharacterCreatorService characterCreator = new();
            SettingsService settings = new();
            RunStateService runState = new();
            DeathResolutionService deathResolution = new();
            SaveService save = new();
            RunProgressService runProgress = new(gameConfig.runChainEncounterCount);
            SceneFlowService sceneFlow = new(HubSceneName, CombatSceneName, inventory, deathResolution, runProgress, runState);

            settings.Initialize();
            Services = new GameServices(gameConfig, alignment, flags, inventory, characterCreator, settings, runState, deathResolution, save, runProgress, sceneFlow);

            activeSave = save.LoadOrCreate();
            ApplySave(activeSave);
            HookAutosave();

            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void Start()
        {
            string desiredScene = ResolveDesiredBootScene();
            if (string.IsNullOrWhiteSpace(desiredScene))
            {
                return;
            }

            string activeScene = SceneManager.GetActiveScene().name;

            if (activeScene == desiredScene)
            {
                return;
            }

            SceneManager.LoadScene(desiredScene, LoadSceneMode.Single);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }

        public void RequestAutosave()
        {
            SaveNow();
        }

        public SaveDataV1 BuildCurrentSave()
        {
            return new SaveDataV1
            {
                saveVersion = SaveService.CurrentVersion,
                alignment = Services.Alignment.Alignment,
                flags = Services.Flags.Export(),
                inventory = Services.Inventory.Export(),
                npcStates = activeSave?.npcStates ?? new System.Collections.Generic.List<NpcStateSaveData>(),
                characterSelection = Services.CharacterCreator.Selection,
                runState = Services.RunState.Export(),
            };
        }

        public void SaveNow()
        {
            activeSave = BuildCurrentSave();
            Services.Save.SaveNow(activeSave);
        }

        private void ApplySave(SaveDataV1 data)
        {
            if (data == null)
            {
                return;
            }

            activeSave = data;
            Services.Alignment.SetAlignment(data.alignment);
            Services.Flags.Import(data.flags);
            Services.Inventory.Import(data.inventory);
            Services.CharacterCreator.Import(data.characterSelection);
            Services.RunState.Import(data.runState);
        }

        private void HookAutosave()
        {
            Services.Alignment.AlignmentChanged += (_, _) => SaveNow();
            Services.Flags.FlagsChanged += SaveNow;
            Services.Inventory.InventoryChanged += SaveNow;
            Services.CharacterCreator.SelectionChanged += SaveNow;
            Services.RunState.StateChanged += SaveNow;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (Services == null)
            {
                return;
            }

            HubVariantController variantController = FindFirstObjectByType<HubVariantController>();
            if (variantController != null)
            {
                variantController.Refresh(Services.Alignment.CurrentTier);
            }

            CharacterCreatorController creatorController = FindFirstObjectByType<CharacterCreatorController>();
            if (creatorController != null)
            {
                creatorController.ApplyFromService();
            }

            DevDebugOverlay overlay = FindFirstObjectByType<DevDebugOverlay>();
            if (overlay == null)
            {
                _ = new GameObject("DevDebugOverlay", typeof(DevDebugOverlay));
            }
        }

        private static string ResolveDesiredBootScene()
        {
            string requested = ParseQueryStringValue(Application.absoluteURL, "scene");
            if (string.Equals(requested, HubSceneName, StringComparison.OrdinalIgnoreCase))
            {
                return HubSceneName;
            }

            if (string.Equals(requested, CombatSceneName, StringComparison.OrdinalIgnoreCase))
            {
                return CombatSceneName;
            }

            if (string.Equals(requested, MainMenuSceneName, StringComparison.OrdinalIgnoreCase))
            {
                return MainMenuSceneName;
            }

            return string.Empty;
        }

        private static string ParseQueryStringValue(string url, string key)
        {
            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }

            try
            {
                Uri uri = new(url);
                string query = uri.Query;
                if (string.IsNullOrWhiteSpace(query))
                {
                    return string.Empty;
                }

                string trimmed = query.TrimStart('?');
                string[] pairs = trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < pairs.Length; i++)
                {
                    string[] keyValue = pairs[i].Split('=', 2);
                    if (keyValue.Length != 2)
                    {
                        continue;
                    }

                    if (!string.Equals(Uri.UnescapeDataString(keyValue[0]), key, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    return Uri.UnescapeDataString(keyValue[1]);
                }
            }
            catch
            {
                return string.Empty;
            }

            return string.Empty;
        }
    }
}
