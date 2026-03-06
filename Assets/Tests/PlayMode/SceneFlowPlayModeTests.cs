using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BlackLedger.Data;
using BlackLedger.Systems;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace BlackLedger.Tests
{
    public sealed class SceneFlowPlayModeTests
    {
        private sealed class FakeSceneLoader : ISceneLoader
        {
            public readonly List<string> LoadedScenes = new();

            public void LoadScene(string sceneName, LoadSceneMode mode)
            {
                LoadedScenes.Add(sceneName);
            }
        }

        [Test]
        public void ReturnToHub_DeathExit_StripsContrabandAndResetsRun()
        {
            InventoryService inventory = new();
            inventory.AddItem("gear.ration", ItemCategory.CarryInGear, 1);
            inventory.AddItem("contraband.embers", ItemCategory.Contraband, 2);

            RunProgressService runProgress = new(3);
            runProgress.StartNewRun();

            FakeSceneLoader loader = new();
            SceneFlowService flow = new("Hub_Undercathedral", "Combat_Sandbox", inventory, new DeathResolutionService(), runProgress, null, loader);

            flow.ReturnToHub(RunExitReason.Death);

            Assert.AreEqual(RunExitReason.Death, flow.LastExitReason);
            Assert.AreEqual("Hub_Undercathedral", loader.LoadedScenes[^1]);
            Assert.IsFalse(runProgress.IsRunActive);
            Assert.IsFalse(inventory.Items.Any(x => x.category == ItemCategory.Contraband));
            Assert.IsTrue(inventory.Items.Any(x => x.category == ItemCategory.CarryInGear));
        }

        [Test]
        public void CombatChain_AdvancesAcrossThreeEncounters_ThenCompletes()
        {
            InventoryService inventory = new();
            RunProgressService runProgress = new(3);
            FakeSceneLoader loader = new();

            SceneFlowService flow = new("Hub_Undercathedral", "Combat_Sandbox", inventory, new DeathResolutionService(), runProgress, null, loader);

            flow.LoadCombat();
            Assert.AreEqual("Combat_Sandbox", loader.LoadedScenes[^1]);
            Assert.IsTrue(runProgress.IsRunActive);
            Assert.AreEqual(1, runProgress.CurrentEncounterIndex);

            bool hasSecond = flow.TryAdvanceCombatChain();
            bool hasThird = flow.TryAdvanceCombatChain();
            bool completed = flow.TryAdvanceCombatChain();

            Assert.IsTrue(hasSecond);
            Assert.IsTrue(hasThird);
            Assert.IsFalse(completed);
            Assert.IsFalse(runProgress.IsRunActive);
            Assert.AreEqual(0, runProgress.CurrentEncounterIndex);
        }

        [UnityTest]
        public IEnumerator SaveRehydration_PersistsState_AfterSimulatedSceneTransitions()
        {
            string fileName = $"playmode_save_{Guid.NewGuid():N}.json";
            SaveService save = new(fileName);

            try
            {
                AlignmentService alignment = new(-100, 100, 40, -40);
                FlagService flags = new();
                InventoryService inventory = new();
                CharacterCreatorService creator = new();

                alignment.SetAlignment(47);
                flags.GrantFlag("wrath_unleashed");
                inventory.AddItem("quest.token.choir", ItemCategory.QuestToken, 1);
                creator.SetBodyType(BodyType.B);
                creator.SetHairIndex(1);
                creator.SetSkinToneIndex(3);

                RunProgressService run = new(3);
                FakeSceneLoader loader = new();
                SceneFlowService flow = new("Hub_Undercathedral", "Combat_Sandbox", inventory, new DeathResolutionService(), run, null, loader);

                flow.LoadCombat();
                yield return null;
                flow.ReturnToHub(RunExitReason.Victory);
                yield return null;

                SaveDataV1 outgoing = new()
                {
                    saveVersion = SaveService.CurrentVersion,
                    alignment = alignment.Alignment,
                    flags = flags.Export(),
                    inventory = inventory.Export(),
                    npcStates = new List<NpcStateSaveData>(),
                    characterSelection = creator.Selection,
                };

                save.SaveNow(outgoing);
                SaveDataV1 loaded = save.LoadOrCreate();

                AlignmentService loadedAlignment = new(-100, 100, 40, -40);
                FlagService loadedFlags = new();
                InventoryService loadedInventory = new();
                CharacterCreatorService loadedCreator = new();

                loadedAlignment.SetAlignment(loaded.alignment);
                loadedFlags.Import(loaded.flags);
                loadedInventory.Import(loaded.inventory);
                loadedCreator.Import(loaded.characterSelection);

                Assert.AreEqual(47, loadedAlignment.Alignment);
                Assert.IsTrue(loadedFlags.HasFlag("wrath_unleashed"));
                Assert.IsTrue(loadedInventory.Items.Any(x => x.itemId == "quest.token.choir"));
                Assert.AreEqual(BodyType.B, loadedCreator.Selection.bodyType);
                Assert.AreEqual(1, loadedCreator.Selection.hairIndex);
                Assert.AreEqual(3, loadedCreator.Selection.skinToneIndex);
                Assert.AreEqual("Hub_Undercathedral", loader.LoadedScenes[^1]);
            }
            finally
            {
                if (File.Exists(save.SavePath))
                {
                    File.Delete(save.SavePath);
                }
            }
        }
    }
}
