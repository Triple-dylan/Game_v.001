using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackLedger.Data;
using BlackLedger.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace BlackLedger.Combat
{
    public sealed class CombatSessionController : MonoBehaviour
    {
        private enum PostEncounterAction
        {
            ReturnToHub = 0,
            LoadNextEncounter = 1,
        }

        [Header("References")]
        [SerializeField] private CombatHandController handController;
        [SerializeField] private EnemyProxyController enemyProxy;
        [SerializeField] private CombatVfxSpawner vfxSpawner;
        [SerializeField] private CameraShakeHook cameraShake;
        [SerializeField] private Transform enemyHitPoint;
        [SerializeField] private Text statusText;
        [SerializeField] private Text playerStatsText;
        [SerializeField] private Text enemyStatsText;
        [SerializeField] private Text deckStatsText;
        [SerializeField] private Text enemyIntentText;
        [SerializeField] private Text eventLogText;
        [SerializeField] private Button playHandButton;
        [SerializeField] private Button endTurnButton;
        [SerializeField] private Button mulliganButton;
        [SerializeField] private Button returnToHubButton;

        [Header("Content Overrides")]
        [SerializeField] private List<CardDefinitionSO> skillPoolOverride = new();

        private readonly DeckRuntimeState playerDeck = new();
        private readonly DeckRuntimeState enemyDeck = new();
        private readonly CombatDeckFactory deckFactory = new();
        private readonly TotemRuntimeService totemRuntime = new();
        private readonly FatigueRuntimeService fatigueRuntime = new();
        private readonly Queue<string> eventLogEntries = new();

        private CombatRulesService rulesService;
        private EnemyDecisionService enemyDecisionService;
        private IReadOnlyList<CardDefinitionSO> playerSkillPool = new List<CardDefinitionSO>();
        private IReadOnlyList<CardDefinitionSO> enemySkillPool = new List<CardDefinitionSO>();
        private EnemyArchetypeProfileSO activeEnemyProfile;
        private TotemDefinitionSO selectedTotem;
        private EnemyDecisionService.EnemyDecision cachedEnemyIntent;

        private bool encounterResolved;
        private bool playerTurn;
        private bool actionInProgress;
        private bool mulliganAvailable = true;
        private bool playerHasTakenActionThisTurn;
        private bool pairTotemTriggeredThisTurn;
        private bool bossPhaseTwoActivated;

        private int playerHealth;
        private int playerShield;
        private int enemyShield;
        private int enemyMaxHealth;
        private int turnCounter;
        private int playerOutgoingDamageDebuffFlat;
        private float playerOutgoingDamageDebuffPercent;
        private int enemyOutgoingDamageDebuffFlat;
        private float enemyOutgoingDamageDebuffPercent;
        private int playerFatigueCounter;
        private int enemyFatigueCounter;
        private RunExitReason pendingExitReason;
        private PostEncounterAction pendingAction = PostEncounterAction.ReturnToHub;
        private const int MaxEventLogEntries = 5;

        private GameConfigSO Config => GameBootstrap.Services.Config;
        public bool EncounterResolved => encounterResolved;
        public int CurrentPlayerHealth => playerHealth;
        public int CurrentEnemyHealth => enemyProxy != null ? enemyProxy.CurrentHealth : 0;
        public RunExitReason PendingExitReason => pendingExitReason;

        public void Configure(
            CombatHandController hand,
            EnemyProxyController enemy,
            CombatVfxSpawner vfx,
            CameraShakeHook shakeHook,
            Transform hitPoint,
            Text status,
            Button returnButton,
            Button playButton,
            Button endButton,
            Button mulliganActionButton,
            List<CardDefinitionSO> overrideSkills)
        {
            handController = hand;
            enemyProxy = enemy;
            vfxSpawner = vfx;
            cameraShake = shakeHook;
            enemyHitPoint = hitPoint;
            statusText = status;
            returnToHubButton = returnButton;
            playHandButton = playButton;
            endTurnButton = endButton;
            mulliganButton = mulliganActionButton;
            skillPoolOverride = overrideSkills ?? new List<CardDefinitionSO>();
        }

        private void Start()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            if (handController == null || enemyProxy == null)
            {
                Debug.LogError("CombatSessionController missing required references.");
                return;
            }

            rulesService = new CombatRulesService();
            enemyDecisionService = new EnemyDecisionService(rulesService);

            GameBootstrap.Services.RunProgress.SetTotalEncounters(Config.runChainEncounterCount);
            GameBootstrap.Services.RunProgress.EnsureRunStarted();

            playerFatigueCounter = Mathf.Max(0, GameBootstrap.Services.RunState.FatigueCounter);
            playerHealth = Mathf.Max(1, Config.playerMaxHealth);
            playerShield = 0;
            enemyShield = 0;
            turnCounter = 0;
            enemyFatigueCounter = 0;
            bossPhaseTwoActivated = false;

            enemyMaxHealth = Mathf.Max(1, Config.enemyMaxHealth);
            enemyProxy.Initialize(enemyMaxHealth);
            activeEnemyProfile = ResolveEnemyProfile();
            selectedTotem = ResolveSelectedTotem();
            playerSkillPool = ResolvePlayerSkillPool();
            enemySkillPool = ResolveEnemySkillPool(activeEnemyProfile);

            if (returnToHubButton != null)
            {
                returnToHubButton.gameObject.SetActive(false);
                returnToHubButton.onClick.AddListener(ContinueAfterResolution);
            }

            if (playHandButton != null)
            {
                playHandButton.onClick.AddListener(OnPlayHandPressed);
            }

            if (endTurnButton != null)
            {
                endTurnButton.onClick.AddListener(OnEndTurnPressed);
            }

            if (mulliganButton != null)
            {
                mulliganButton.onClick.AddListener(OnMulliganPressed);
            }

            playerDeck.Initialize(deckFactory.BuildCombatDeck(playerSkillPool), true);
            enemyDeck.Initialize(deckFactory.BuildCombatDeck(enemySkillPool), true);
            _ = playerDeck.DrawWithAceBonus(Mathf.Max(1, Config.startingHandSize), GetPlayerAceBonusDrawCount());
            _ = enemyDeck.DrawWithAceBonus(Mathf.Max(1, Config.startingHandSize), Mathf.Max(0, Config.aceBonusDraw));

            handController.Initialize(playerDeck.Hand, HandleSelectionChanged);
            GameBootstrap.Services.RunState.CapturePlayerDeckState(playerDeck);
            UpdateStatus("Engagement started. Select cards, mulligan once, and play a 5-card hand.");
            BeginPlayerTurn();
        }

        private void Update()
        {
            if (!encounterResolved && Input.GetKeyDown(KeyCode.F8))
            {
                DebugForceBossProfile();
            }
        }

        public void SimulateDeath()
        {
            if (encounterResolved)
            {
                return;
            }

            ResolveEncounter(RunExitReason.Death, "You fell in combat.", PostEncounterAction.ReturnToHub);
        }

        public void SimulateVictory()
        {
            if (encounterResolved)
            {
                return;
            }

            bool hasNext = GameBootstrap.Services.SceneFlow.TryAdvanceCombatChain();
            if (hasNext)
            {
                ResolveEncounter(
                    RunExitReason.Victory,
                    BuildEncounterStatusPrefix("Encounter cleared. Continue to next."),
                    PostEncounterAction.LoadNextEncounter);
                return;
            }

            ResolveEncounter(
                RunExitReason.Victory,
                "Chain complete. Return to hub.",
                PostEncounterAction.ReturnToHub);
        }

        public void DebugForceBossProfile()
        {
            if (encounterResolved || GameBootstrap.Services == null)
            {
                return;
            }

            EnemyArchetypeProfileSO boss = null;
            if (Config.enemyArchetypes != null)
            {
                for (int i = 0; i < Config.enemyArchetypes.Count; i++)
                {
                    EnemyArchetypeProfileSO profile = Config.enemyArchetypes[i];
                    if (profile != null && profile.ArchetypeType == EnemyArchetypeType.CathedralInquisitorBoss)
                    {
                        boss = profile;
                        break;
                    }
                }
            }

            if (boss == null)
            {
                UpdateStatus(BuildEncounterStatusPrefix("No boss archetype configured."));
                return;
            }

            activeEnemyProfile = boss;
            enemySkillPool = ResolveEnemySkillPool(activeEnemyProfile);
            enemyDeck.Initialize(deckFactory.BuildCombatDeck(enemySkillPool), true);
            _ = enemyDeck.DrawWithAceBonus(Mathf.Max(1, Config.startingHandSize), Mathf.Max(0, Config.aceBonusDraw));
            enemyMaxHealth = Mathf.Max(1, Config.enemyMaxHealth);
            enemyProxy.Initialize(enemyMaxHealth);
            enemyShield = 0;
            enemyFatigueCounter = 0;
            bossPhaseTwoActivated = false;
            enemyOutgoingDamageDebuffFlat = 0;
            enemyOutgoingDamageDebuffPercent = 0f;

            RebuildEnemyIntentPreview();
            RefreshHud();
            UpdateStatus(BuildEncounterStatusPrefix("Debug: forced Cathedral Inquisitor profile (F8)."));
        }

        private void OnPlayHandPressed()
        {
            if (encounterResolved || !playerTurn || actionInProgress)
            {
                return;
            }

            List<int> normalIndices = handController.GetSelectedNormalIndices();
            int skillIndex = handController.GetSelectedSkillIndex();
            List<CardDefinitionSO> normalCards = ResolveCardsFromIndices(playerDeck.Hand, normalIndices);
            CardDefinitionSO skill = ResolveCardAtIndex(playerDeck.Hand, skillIndex);

            if (!rulesService.ValidatePlay(normalCards, skill, Config, out string reason))
            {
                UpdateStatus(reason);
                return;
            }

            StartCoroutine(ResolvePlayerPlayRoutine(normalIndices, normalCards, skillIndex, skill));
        }

        private void OnEndTurnPressed()
        {
            if (encounterResolved || !playerTurn || actionInProgress)
            {
                return;
            }

            StartCoroutine(ResolvePlayerPassRoutine());
        }

        private void OnMulliganPressed()
        {
            if (encounterResolved || actionInProgress || !playerTurn || !mulliganAvailable || playerHasTakenActionThisTurn)
            {
                return;
            }

            List<int> selected = handController.GetAllSelectedIndices();
            if (selected.Count == 0)
            {
                UpdateStatus($"Select up to {Mathf.Max(1, Config.maxMulliganSwapCount)} cards to mulligan.");
                return;
            }

            int swapped = playerDeck.MulliganSelected(selected, Mathf.Max(1, Config.maxMulliganSwapCount));
            if (swapped <= 0)
            {
                UpdateStatus("Mulligan failed.");
                return;
            }

            mulliganAvailable = false;
            handController.SetHand(playerDeck.Hand);
            GameBootstrap.Services.RunState.CapturePlayerDeckState(playerDeck);
            GameBootstrap.Instance?.RequestAutosave();
            UpdateStatus(BuildEncounterStatusPrefix($"Mulligan swapped {swapped} card(s)."));
            RefreshHud();
            UpdateActionButtons();
        }

        private IEnumerator ResolvePlayerPlayRoutine(
            IReadOnlyList<int> normalIndices,
            IReadOnlyList<CardDefinitionSO> normalCards,
            int skillIndex,
            CardDefinitionSO selectedSkill)
        {
            actionInProgress = true;
            playerHasTakenActionThisTurn = true;
            handController.SetInputEnabled(false);
            UpdateActionButtons();

            CombatRulesService.ActionResolution resolved = rulesService.Resolve(normalCards, selectedSkill, Config);
            int outgoingDamage = ApplyOutgoingDebuff(
                resolved.finalDamage,
                ref playerOutgoingDamageDebuffFlat,
                ref playerOutgoingDamageDebuffPercent);
            bool critTriggered = RollCrit(resolved.bonusCritChance);
            if (critTriggered)
            {
                outgoingDamage = Mathf.RoundToInt(outgoingDamage * 1.5f);
            }

            yield return handController.AnimateSelectedToDiscard(normalIndices, skillIndex);

            ConsumePlayedCards(playerDeck, normalIndices, skillIndex, selectedSkill);
            ApplyResolutionSelfBuffs(isPlayer: true, resolved);
            ApplyResolutionGeneratedCards(playerDeck, playerSkillPool, resolved, isPlayer: true);
            ApplyTotemPairTrigger(resolved);

            int absorbedByEnemy = Mathf.Min(enemyShield, outgoingDamage);
            enemyShield -= absorbedByEnemy;
            outgoingDamage -= absorbedByEnemy;
            bool enemyDefeated = enemyProxy.ApplyHit(Mathf.Max(0, outgoingDamage));
            enemyProxy.FlashHit(Config.enemyHitFlashSeconds);

            Vector3 hitPosition = enemyHitPoint != null
                ? enemyHitPoint.position
                : enemyProxy.transform.position + Vector3.up * 1.2f;
            vfxSpawner?.SpawnHit(hitPosition);
            cameraShake?.Shake(Config.cameraShakeAmplitude);

            enemyOutgoingDamageDebuffFlat += resolved.enemyDamageDownFlat;
            enemyOutgoingDamageDebuffPercent += Mathf.Max(0f, resolved.enemyDamageDownPercent);

            handController.ClearSelection();
            handController.SetHand(playerDeck.Hand);
            GameBootstrap.Services.RunState.CapturePlayerDeckState(playerDeck);
            RefreshHud();

            if (selectedSkill != null && selectedSkill.IsRareRecallItem)
            {
                ResolveEncounter(
                    RunExitReason.RareItemEscape,
                    BuildEncounterStatusPrefix("Rare recall invoked. Returning to hub."),
                    PostEncounterAction.ReturnToHub);
                yield break;
            }

            if (enemyDefeated)
            {
                bool hasNext = GameBootstrap.Services.SceneFlow.TryAdvanceCombatChain();
                if (hasNext)
                {
                    ResolveEncounter(
                        RunExitReason.Victory,
                        BuildEncounterStatusPrefix("Encounter cleared. Continue to next."),
                        PostEncounterAction.LoadNextEncounter);
                }
                else
                {
                    ResolveEncounter(
                        RunExitReason.Victory,
                        BuildEncounterStatusPrefix("Chain complete. Return to hub."),
                        PostEncounterAction.ReturnToHub);
                }

                yield break;
            }

            TryActivateBossPhaseTwo();

            string message =
                $"Turn {turnCounter} | {resolved.pokerResult.HandType} -> {outgoingDamage}" +
                (critTriggered ? " (CRIT)" : string.Empty) +
                $" | Enemy HP {enemyProxy.CurrentHealth} Shield {enemyShield}";
            UpdateStatus(BuildEncounterStatusPrefix(message));

            yield return ResolvePlayerEndTurnIntoEnemyRoutine();
        }

        private IEnumerator ResolvePlayerPassRoutine()
        {
            actionInProgress = true;
            handController.SetInputEnabled(false);
            UpdateStatus(BuildEncounterStatusPrefix("Player passes."));
            yield return ResolvePlayerEndTurnIntoEnemyRoutine();
        }

        private IEnumerator ResolvePlayerEndTurnIntoEnemyRoutine()
        {
            ApplyPlayerEndOfTurnTotem();
            if (ApplyFatigueIfNeeded(playerDeck, true))
            {
                ResolveEncounter(
                    RunExitReason.Death,
                    BuildEncounterStatusPrefix("Player died to fatigue."),
                    PostEncounterAction.ReturnToHub);
                yield break;
            }

            yield return EnemyTurnRoutine();
        }

        private IEnumerator EnemyTurnRoutine()
        {
            playerTurn = false;
            UpdateActionButtons();
            yield return new WaitForSeconds(0.2f);

            TryActivateBossPhaseTwo();
            int enemyDrawCount = Mathf.Max(0, Config.drawPerTurn) + GetBossPhaseExtraDraw();
            _ = enemyDeck.DrawWithAceBonus(enemyDrawCount, Mathf.Max(0, Config.aceBonusDraw));

            EnemyDecisionService.DecisionTuning tuning = BuildEnemyDecisionTuning();
            EnemyDecisionService.EnemyDecision decision = enemyDecisionService.ChooseDecision(enemyDeck.Hand, Config, activeEnemyProfile, tuning);
            cachedEnemyIntent = decision;
            if (decision.IsPlayable)
            {
                List<CardDefinitionSO> normals = ResolveCardsFromIndices(enemyDeck.Hand, decision.selectedNormalIndices);
                CardDefinitionSO skill = ResolveCardAtIndex(enemyDeck.Hand, decision.selectedSkillIndex);

                CombatRulesService.ActionResolution resolved = rulesService.Resolve(normals, skill, Config);
                int outgoingDamage = ApplyOutgoingDebuff(
                    resolved.finalDamage,
                    ref enemyOutgoingDamageDebuffFlat,
                    ref enemyOutgoingDamageDebuffPercent);
                outgoingDamage += GetBossPhaseFlatDamageBonus();
                bool critTriggered = RollCrit(resolved.bonusCritChance);
                if (critTriggered)
                {
                    outgoingDamage = Mathf.RoundToInt(outgoingDamage * 1.5f);
                }

                ConsumePlayedCards(enemyDeck, decision.selectedNormalIndices, decision.selectedSkillIndex, skill);
                ApplyResolutionSelfBuffs(isPlayer: false, resolved);
                ApplyResolutionGeneratedCards(enemyDeck, enemySkillPool, resolved, isPlayer: false);

                int absorbed = Mathf.Min(playerShield, outgoingDamage);
                playerShield -= absorbed;
                outgoingDamage -= absorbed;
                playerHealth = Mathf.Max(0, playerHealth - Mathf.Max(0, outgoingDamage));
                playerOutgoingDamageDebuffFlat += resolved.enemyDamageDownFlat;
                playerOutgoingDamageDebuffPercent += Mathf.Max(0f, resolved.enemyDamageDownPercent);

                string enemyName = activeEnemyProfile != null ? activeEnemyProfile.DisplayName : "Enemy";
                UpdateStatus(BuildEncounterStatusPrefix(
                    $"{enemyName} plays {resolved.pokerResult.HandType} for {outgoingDamage}" +
                    (critTriggered ? " (CRIT)" : string.Empty) +
                    $" | Player HP {playerHealth} Shield {playerShield}."));
            }
            else
            {
                UpdateStatus(BuildEncounterStatusPrefix("Enemy passes. No legal 5-card play."));
            }

            if (playerHealth <= 0)
            {
                ResolveEncounter(
                    RunExitReason.Death,
                    BuildEncounterStatusPrefix("You were overwhelmed."),
                    PostEncounterAction.ReturnToHub);
                yield break;
            }

            if (ApplyFatigueIfNeeded(enemyDeck, false))
            {
                bool hasNext = GameBootstrap.Services.SceneFlow.TryAdvanceCombatChain();
                if (hasNext)
                {
                    ResolveEncounter(
                        RunExitReason.Victory,
                        BuildEncounterStatusPrefix("Enemy died to fatigue. Continue to next."),
                        PostEncounterAction.LoadNextEncounter);
                }
                else
                {
                    ResolveEncounter(
                        RunExitReason.Victory,
                        BuildEncounterStatusPrefix("Enemy died to fatigue. Chain complete."),
                        PostEncounterAction.ReturnToHub);
                }

                yield break;
            }

            yield return new WaitForSeconds(0.2f);
            BeginPlayerTurn();
        }

        private void BeginPlayerTurn()
        {
            if (encounterResolved)
            {
                return;
            }

            playerTurn = true;
            actionInProgress = false;
            playerHasTakenActionThisTurn = false;
            pairTotemTriggeredThisTurn = false;
            turnCounter += 1;

            _ = playerDeck.DrawWithAceBonus(Mathf.Max(0, Config.drawPerTurn), GetPlayerAceBonusDrawCount());
            handController.SetHand(playerDeck.Hand);
            handController.SetInputEnabled(true);
            GameBootstrap.Services.RunState.CapturePlayerDeckState(playerDeck);
            RebuildEnemyIntentPreview();
            RefreshHud();
            UpdateStatus(BuildEncounterStatusPrefix($"Turn {turnCounter}. Select exactly {Config.normalCardsPerPlay} normal cards and optional skill."));
            UpdateActionButtons();
        }

        private void HandleSelectionChanged()
        {
            UpdateActionButtons();
            RefreshHud();
        }

        private void UpdateActionButtons()
        {
            bool canInteract = !encounterResolved && !actionInProgress && playerTurn;
            if (playHandButton != null)
            {
                List<CardDefinitionSO> selectedNormals = ResolveCardsFromIndices(playerDeck.Hand, handController.GetSelectedNormalIndices());
                CardDefinitionSO selectedSkill = ResolveCardAtIndex(playerDeck.Hand, handController.GetSelectedSkillIndex());
                bool validPlay = canInteract && rulesService != null && rulesService.ValidatePlay(selectedNormals, selectedSkill, Config, out _);
                playHandButton.interactable = validPlay;
            }

            if (endTurnButton != null)
            {
                endTurnButton.interactable = canInteract;
            }

            if (mulliganButton != null)
            {
                mulliganButton.interactable = canInteract && mulliganAvailable && !playerHasTakenActionThisTurn;
            }
        }

        private void ResolveEncounter(RunExitReason reason, string message, PostEncounterAction action)
        {
            encounterResolved = true;
            actionInProgress = false;
            playerTurn = false;
            pendingExitReason = reason;
            pendingAction = action;
            UpdateStatus(message);
            RefreshHud();
            handController.SetInputEnabled(false);
            UpdateActionButtons();

            if (returnToHubButton != null)
            {
                Text buttonLabel = returnToHubButton.GetComponentInChildren<Text>();
                if (buttonLabel != null)
                {
                    buttonLabel.text = pendingAction == PostEncounterAction.LoadNextEncounter ? "Next Encounter" : "Return to Hub";
                }

                returnToHubButton.gameObject.SetActive(true);
            }
            else
            {
                StartCoroutine(AutoReturnRoutine());
            }

            GameBootstrap.Services.RunState.CapturePlayerDeckState(playerDeck);
            GameBootstrap.Instance?.RequestAutosave();
        }

        private IEnumerator AutoReturnRoutine()
        {
            yield return new WaitForSeconds(1.0f);
            ContinueAfterResolution();
        }

        private void ContinueAfterResolution()
        {
            if (!encounterResolved || GameBootstrap.Services == null)
            {
                return;
            }

            if (pendingAction == PostEncounterAction.LoadNextEncounter)
            {
                GameBootstrap.Services.SceneFlow.LoadNextCombatEncounter();
                return;
            }

            GameBootstrap.Services.SceneFlow.ReturnToHub(pendingExitReason);
            GameBootstrap.Instance?.RequestAutosave();
        }

        private void UpdateStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }

            AppendEvent(message);
            RefreshEventLogView();
        }

        private string BuildEncounterStatusPrefix(string message)
        {
            int current = GameBootstrap.Services.RunProgress.CurrentEncounterIndex;
            int total = GameBootstrap.Services.RunProgress.TotalEncounters;
            return $"Encounter {current}/{total}: {message}";
        }

        private void RefreshHud()
        {
            if (playerStatsText != null)
            {
                playerStatsText.text = $"Player HP {playerHealth}  Shield {playerShield}  Fatigue {playerFatigueCounter}";
            }

            if (enemyStatsText != null)
            {
                string enemyName = activeEnemyProfile != null ? activeEnemyProfile.DisplayName : "Enemy";
                string phaseLabel = bossPhaseTwoActivated ? "Phase II" : "Phase I";
                enemyStatsText.text = $"{enemyName} [{phaseLabel}] HP {enemyProxy.CurrentHealth}  Shield {enemyShield}  Fatigue {enemyFatigueCounter}";
            }

            if (deckStatsText != null)
            {
                string totemText = selectedTotem != null ? selectedTotem.DisplayName : "None";
                int selectedNormals = handController != null ? handController.SelectedNormalCount : 0;
                bool selectedSkill = handController != null && handController.HasSelectedSkill;
                deckStatsText.text =
                    $"Hand {playerDeck.HandCount} (Normals {playerDeck.CountNormalCardsInHand()}) | " +
                    $"Selected {selectedNormals}/5 + Skill {(selectedSkill ? "Yes" : "No")} | " +
                    $"Draw {playerDeck.DrawPileCount} | Discard {playerDeck.DiscardPile.Count} | Totem: {totemText}";
            }

            if (enemyIntentText != null)
            {
                enemyIntentText.text = BuildEnemyIntentText();
            }

            RefreshEventLogView();
        }

        private TotemDefinitionSO ResolveSelectedTotem()
        {
            string selectedId = GameBootstrap.Services.RunState.SelectedTotemId;
            if (string.IsNullOrWhiteSpace(selectedId))
            {
                return Config.totemPool != null && Config.totemPool.Count > 0 ? Config.totemPool[0] : null;
            }

            for (int i = 0; i < Config.totemPool.Count; i++)
            {
                TotemDefinitionSO candidate = Config.totemPool[i];
                if (candidate != null && candidate.TotemId == selectedId)
                {
                    return candidate;
                }
            }

            return null;
        }

        private EnemyArchetypeProfileSO ResolveEnemyProfile()
        {
            int encounter = Mathf.Max(1, GameBootstrap.Services.RunProgress.CurrentEncounterIndex);
            EnemyArchetypeType desired = encounter switch
            {
                1 => EnemyArchetypeType.PenitentWarden,
                2 => EnemyArchetypeType.ProfaneDuelist,
                3 => EnemyArchetypeType.CovenantSeer,
                _ => EnemyArchetypeType.CathedralInquisitorBoss,
            };

            if (Config.enemyArchetypes != null)
            {
                for (int i = 0; i < Config.enemyArchetypes.Count; i++)
                {
                    EnemyArchetypeProfileSO profile = Config.enemyArchetypes[i];
                    if (profile != null && profile.ArchetypeType == desired)
                    {
                        return profile;
                    }
                }
            }

            return Config.enemyArchetypes != null && Config.enemyArchetypes.Count > 0
                ? Config.enemyArchetypes[0]
                : null;
        }

        private IReadOnlyList<CardDefinitionSO> ResolvePlayerSkillPool()
        {
            if (skillPoolOverride != null && skillPoolOverride.Count > 0)
            {
                return skillPoolOverride.Where(card => card != null && card.IsSkillCard).ToList();
            }

            if (Config.skillCardPool != null && Config.skillCardPool.Count > 0)
            {
                return Config.skillCardPool.Where(card => card != null && card.IsSkillCard).ToList();
            }

            return new List<CardDefinitionSO>();
        }

        private IReadOnlyList<CardDefinitionSO> ResolveEnemySkillPool(EnemyArchetypeProfileSO profile)
        {
            if (profile != null && profile.SkillCards != null && profile.SkillCards.Count > 0)
            {
                return profile.SkillCards.Where(card => card != null && card.IsSkillCard).ToList();
            }

            return ResolvePlayerSkillPool();
        }

        private List<CardDefinitionSO> ResolveCardsFromIndices(IReadOnlyList<CardDefinitionSO> source, IReadOnlyList<int> indices)
        {
            List<CardDefinitionSO> cards = new();
            if (source == null || indices == null)
            {
                return cards;
            }

            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];
                if (index < 0 || index >= source.Count)
                {
                    continue;
                }

                CardDefinitionSO card = source[index];
                if (card != null)
                {
                    cards.Add(card);
                }
            }

            return cards;
        }

        private static CardDefinitionSO ResolveCardAtIndex(IReadOnlyList<CardDefinitionSO> source, int index)
        {
            if (source == null || index < 0 || index >= source.Count)
            {
                return null;
            }

            return source[index];
        }

        private int GetPlayerAceBonusDrawCount()
        {
            return totemRuntime.GetAceBonusDraw(Mathf.Max(0, Config.aceBonusDraw), selectedTotem);
        }

        private EnemyDecisionService.DecisionTuning BuildEnemyDecisionTuning()
        {
            if (!bossPhaseTwoActivated || activeEnemyProfile == null)
            {
                return EnemyDecisionService.DecisionTuning.Default;
            }

            return new EnemyDecisionService.DecisionTuning(
                activeEnemyProfile.PhaseTwoAggressionMultiplier,
                activeEnemyProfile.PhaseTwoSustainMultiplier,
                activeEnemyProfile.PhaseTwoControlMultiplier,
                0.35f);
        }

        private int GetBossPhaseExtraDraw()
        {
            if (!bossPhaseTwoActivated || activeEnemyProfile == null)
            {
                return 0;
            }

            return Mathf.Max(0, activeEnemyProfile.PhaseTwoDrawBonus);
        }

        private int GetBossPhaseFlatDamageBonus()
        {
            if (!bossPhaseTwoActivated || activeEnemyProfile == null)
            {
                return 0;
            }

            return Mathf.Max(0, activeEnemyProfile.PhaseTwoFlatDamageBonus);
        }

        private void TryActivateBossPhaseTwo()
        {
            if (bossPhaseTwoActivated || activeEnemyProfile == null || !activeEnemyProfile.HasPhaseTwo)
            {
                return;
            }

            float threshold = Mathf.Clamp01(activeEnemyProfile.PhaseTwoHealthThresholdNormalized);
            float normalizedHp = enemyMaxHealth <= 0 ? 0f : enemyProxy.CurrentHealth / (float)enemyMaxHealth;
            if (normalizedHp > threshold)
            {
                return;
            }

            bossPhaseTwoActivated = true;
            enemyShield += 8;
            cameraShake?.Shake(Config.cameraShakeAmplitude * 1.4f);
            Vector3 burstPosition = enemyHitPoint != null
                ? enemyHitPoint.position
                : enemyProxy.transform.position + Vector3.up * 1.2f;
            vfxSpawner?.SpawnHit(burstPosition);
            UpdateStatus(BuildEncounterStatusPrefix("Cathedral Inquisitor enters Phase II. Intent intensifies."));
            RefreshHud();
        }

        private void RebuildEnemyIntentPreview()
        {
            if (enemyDecisionService == null || encounterResolved)
            {
                return;
            }

            cachedEnemyIntent = enemyDecisionService.ChooseDecision(
                enemyDeck.Hand,
                Config,
                activeEnemyProfile,
                BuildEnemyDecisionTuning());
            RefreshHud();
        }

        private string BuildEnemyIntentText()
        {
            string enemyName = activeEnemyProfile != null ? activeEnemyProfile.DisplayName : "Enemy";
            if (cachedEnemyIntent == null || !cachedEnemyIntent.IsPlayable)
            {
                return $"Intent: {enemyName} may pass (no legal 5-card play).";
            }

            List<CardDefinitionSO> normals = ResolveCardsFromIndices(enemyDeck.Hand, cachedEnemyIntent.selectedNormalIndices);
            CardDefinitionSO skill = ResolveCardAtIndex(enemyDeck.Hand, cachedEnemyIntent.selectedSkillIndex);
            if (!rulesService.ValidatePlay(normals, skill, Config, out _))
            {
                return $"Intent: {enemyName} may pass (preview invalid).";
            }

            CombatRulesService.ActionResolution preview = rulesService.Resolve(normals, skill, Config);
            int estimatedDamage = Mathf.Max(0, preview.finalDamage - Mathf.Max(0, enemyOutgoingDamageDebuffFlat));
            estimatedDamage = Mathf.RoundToInt(estimatedDamage * Mathf.Max(0f, 1f - Mathf.Max(0f, enemyOutgoingDamageDebuffPercent)));
            estimatedDamage += GetBossPhaseFlatDamageBonus();

            string skillText = skill != null ? skill.DisplayName : "No overlay";
            return $"Intent: {enemyName} -> {preview.pokerResult.HandType}, {skillText}, est {estimatedDamage} dmg, +{preview.shield} shield, +{preview.heal} heal.";
        }

        private void AppendEvent(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            string compact = message.Replace('\n', ' ').Trim();
            eventLogEntries.Enqueue(compact);
            while (eventLogEntries.Count > MaxEventLogEntries)
            {
                _ = eventLogEntries.Dequeue();
            }
        }

        private void RefreshEventLogView()
        {
            if (eventLogText == null)
            {
                return;
            }

            if (eventLogEntries.Count == 0)
            {
                eventLogText.text = "Event Log\n-";
                return;
            }

            eventLogText.text = "Event Log\n" + string.Join("\n", eventLogEntries.Select(entry => $"- {entry}"));
        }

        private int ApplyOutgoingDebuff(int outgoing, ref int flatDebuff, ref float percentDebuff)
        {
            int result = Mathf.Max(0, outgoing - Mathf.Max(0, flatDebuff));
            result = Mathf.RoundToInt(result * Mathf.Max(0f, 1f - Mathf.Max(0f, percentDebuff)));
            flatDebuff = 0;
            percentDebuff = 0f;
            return Mathf.Max(0, result);
        }

        private static bool RollCrit(float chancePercent)
        {
            if (chancePercent <= 0f)
            {
                return false;
            }

            float roll = Random.value * 100f;
            return roll < chancePercent;
        }

        private void ConsumePlayedCards(
            DeckRuntimeState deck,
            IReadOnlyList<int> normalIndices,
            int skillIndex,
            CardDefinitionSO skill)
        {
            if (deck == null)
            {
                return;
            }

            List<(int index, bool isSkill)> removals = new();
            if (normalIndices != null)
            {
                for (int i = 0; i < normalIndices.Count; i++)
                {
                    removals.Add((normalIndices[i], false));
                }
            }

            if (skill != null && !skill.RetainAfterPlay && skillIndex >= 0)
            {
                removals.Add((skillIndex, true));
            }

            removals = removals
                .Where(entry => entry.index >= 0)
                .OrderByDescending(entry => entry.index)
                .ToList();

            for (int i = 0; i < removals.Count; i++)
            {
                (int index, bool isSkill) entry = removals[i];
                if (!deck.RemoveFromHandAt(entry.index, out CardDefinitionSO removed) || removed == null)
                {
                    continue;
                }

                if (entry.isSkill && skill != null && skill.ExhaustAfterPlay)
                {
                    deck.MoveCardToExhaust(removed);
                    continue;
                }

                deck.MoveCardToDiscard(removed);
            }
        }

        private void ApplyResolutionSelfBuffs(bool isPlayer, CombatRulesService.ActionResolution resolved)
        {
            if (isPlayer)
            {
                playerHealth = Mathf.Min(Config.playerMaxHealth, playerHealth + Mathf.Max(0, resolved.heal));
                playerShield += Mathf.Max(0, resolved.shield);
            }
            else
            {
                enemyShield += Mathf.Max(0, resolved.shield);
                enemyProxy.Heal(Mathf.Max(0, resolved.heal));
            }
        }

        private void ApplyResolutionGeneratedCards(
            DeckRuntimeState deck,
            IReadOnlyList<CardDefinitionSO> skillPool,
            CombatRulesService.ActionResolution resolved,
            bool isPlayer)
        {
            if (deck == null || resolved == null)
            {
                return;
            }

            int bonusAce = isPlayer ? GetPlayerAceBonusDrawCount() : Mathf.Max(0, Config.aceBonusDraw);
            if (resolved.cardsToDraw > 0)
            {
                _ = deck.DrawWithAceBonus(resolved.cardsToDraw, bonusAce);
            }

            for (int i = 0; i < resolved.createRandomNormalToDiscard; i++)
            {
                deck.AddCardToDiscard(deckFactory.CreateRandomPlayingCard());
            }

            for (int i = 0; i < resolved.createRandomSkillToDiscard; i++)
            {
                deck.AddCardToDiscard(deckFactory.ChooseRandomSkill(skillPool));
            }
        }

        private void ApplyTotemPairTrigger(CombatRulesService.ActionResolution resolved)
        {
            if (resolved == null)
            {
                return;
            }

            pairTotemTriggeredThisTurn = totemRuntime.TryApplyPairTrigger(
                selectedTotem,
                resolved.pairTriggered,
                pairTotemTriggeredThisTurn,
                playerDeck,
                deckFactory,
                playerSkillPool);
        }

        private void ApplyPlayerEndOfTurnTotem()
        {
            _ = totemRuntime.ApplyPlayerEndTurnEffect(selectedTotem, playerDeck, deckFactory);
        }

        private bool ApplyFatigueIfNeeded(DeckRuntimeState deck, bool isPlayer)
        {
            if (!fatigueRuntime.ShouldApplyFatigue(Config.fatigueStartsOnEmptyDrawPile, deck))
            {
                return false;
            }

            if (isPlayer)
            {
                _ = fatigueRuntime.ApplyFatigue(ref playerFatigueCounter, ref playerHealth);
                GameBootstrap.Services.RunState.SetFatigueCounter(playerFatigueCounter);
                return playerHealth <= 0;
            }

            int enemyHealth = enemyProxy.CurrentHealth;
            _ = fatigueRuntime.ApplyFatigue(ref enemyFatigueCounter, ref enemyHealth);
            int damage = Mathf.Max(0, enemyProxy.CurrentHealth - enemyHealth);
            if (damage > 0)
            {
                enemyProxy.ApplyHit(damage);
            }

            return enemyProxy.CurrentHealth <= 0;
        }
    }
}
