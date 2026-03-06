using BlackLedger.Data;
using UnityEngine.SceneManagement;

namespace BlackLedger.Systems
{
    public sealed class SceneFlowService
    {
        private readonly string hubSceneName;
        private readonly string combatSceneName;
        private readonly InventoryService inventory;
        private readonly DeathResolutionService deathResolution;
        private readonly RunProgressService runProgress;
        private readonly RunStateService runState;
        private readonly ISceneLoader sceneLoader;

        public SceneFlowService(
            string hubScene,
            string combatScene,
            InventoryService inventoryService,
            DeathResolutionService deathResolutionService,
            RunProgressService runProgressService,
            RunStateService runStateService = null,
            ISceneLoader customSceneLoader = null)
        {
            hubSceneName = hubScene;
            combatSceneName = combatScene;
            inventory = inventoryService;
            deathResolution = deathResolutionService;
            runProgress = runProgressService;
            runState = runStateService;
            sceneLoader = customSceneLoader ?? new UnitySceneLoader();
        }

        public RunExitReason LastExitReason { get; private set; } = RunExitReason.Victory;

        public void LoadCombat(string overrideSceneName = null)
        {
            runProgress.EnsureRunStarted();
            if (runState != null && !runState.IsRunActive)
            {
                runState.StartNewRun(runState.SelectedTotemId);
            }
            string target = string.IsNullOrWhiteSpace(overrideSceneName) ? combatSceneName : overrideSceneName;
            sceneLoader.LoadScene(target, LoadSceneMode.Single);
        }

        public bool TryAdvanceCombatChain()
        {
            return runProgress.AdvanceToNextEncounterOrComplete();
        }

        public void LoadNextCombatEncounter()
        {
            sceneLoader.LoadScene(combatSceneName, LoadSceneMode.Single);
        }

        public void ReturnToHub(RunExitReason reason)
        {
            LastExitReason = reason;
            if (reason == RunExitReason.Death)
            {
                deathResolution.ApplyToInventory(inventory);
            }

            runProgress.ResetRun();
            runState?.MarkRunEnded();
            sceneLoader.LoadScene(hubSceneName, LoadSceneMode.Single);
        }
    }
}
