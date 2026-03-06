using BlackLedger.Data;

namespace BlackLedger.Systems
{
    public sealed class GameServices
    {
        public GameServices(
            GameConfigSO config,
            AlignmentService alignment,
            FlagService flags,
            InventoryService inventory,
            CharacterCreatorService characterCreator,
            SettingsService settings,
            RunStateService runState,
            DeathResolutionService deathResolution,
            SaveService save,
            RunProgressService runProgress,
            SceneFlowService sceneFlow)
        {
            Config = config;
            Alignment = alignment;
            Flags = flags;
            Inventory = inventory;
            CharacterCreator = characterCreator;
            Settings = settings;
            RunState = runState;
            DeathResolution = deathResolution;
            Save = save;
            RunProgress = runProgress;
            SceneFlow = sceneFlow;
        }

        public GameConfigSO Config { get; }
        public AlignmentService Alignment { get; }
        public FlagService Flags { get; }
        public InventoryService Inventory { get; }
        public CharacterCreatorService CharacterCreator { get; }
        public SettingsService Settings { get; }
        public RunStateService RunState { get; }
        public DeathResolutionService DeathResolution { get; }
        public SaveService Save { get; }
        public RunProgressService RunProgress { get; }
        public SceneFlowService SceneFlow { get; }
    }
}
