#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using BlackLedger.Combat;
using BlackLedger.Data;
using BlackLedger.Hub;
using BlackLedger.Systems;
using BlackLedger.UI;
using Cinemachine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace BlackLedger.Editor
{
    public static class ProjectBootstrapEditor
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu_BlackLedger.unity";
        private const string HubScenePath = "Assets/Scenes/Hub_Undercathedral.unity";
        private const string CombatScenePath = "Assets/Scenes/Combat_Sandbox.unity";
        private const string ConfigPath = "Assets/ScriptableObjects/GameConfig.asset";
        private const string CardPrefabPath = "Assets/Prefabs/UI/CombatCard.prefab";

        private const string PlayerHubPrefabPath = "Assets/Prefabs/Player/Player_Hub.prefab";
        private const string PortalPrefabPath = "Assets/Prefabs/Portals/Portal_Starter.prefab";
        private const string CombatPlayerPrefabPath = "Assets/Prefabs/Player/Player_CombatProxy.prefab";
        private const string CombatEnemyPrefabPath = "Assets/Prefabs/NPCs/Enemy_CombatProxy.prefab";
        private const string CombatStagePrefabPath = "Assets/Prefabs/Combat/Combat_Stage.prefab";

        private const string NpcGreedPrefabPath = "Assets/Prefabs/NPCs/NPC_Greed.prefab";
        private const string NpcWrathPrefabPath = "Assets/Prefabs/NPCs/NPC_Wrath.prefab";
        private const string NpcPridePrefabPath = "Assets/Prefabs/NPCs/NPC_Pride.prefab";
        private const string NpcLustPrefabPath = "Assets/Prefabs/NPCs/NPC_Lust.prefab";

        [MenuItem("Tools/Black Ledger/Bootstrap Vertical Slice")]
        public static void BootstrapVerticalSlice()
        {
            BootstrapVerticalSliceCore();

            EditorUtility.DisplayDialog(
                "Black Ledger Bootstrap",
                "Scenes, authored prefabs/material passes, and sample ScriptableObjects are ready.",
                "OK");
        }

        public static void BootstrapVerticalSliceSilent()
        {
            BootstrapVerticalSliceCore();
        }

        private static void BootstrapVerticalSliceCore()
        {
            EnsureDirectories();

            GameConfigSO config = GetOrCreateGameConfig();
            Dictionary<string, Material> materials = CreateMaterialLibrary();
            Dictionary<string, DialogueNodeSO> dialogues = CreateDialogueAssets();
            List<CardDefinitionSO> skillCards = CreateCardAssets();
            List<TotemDefinitionSO> totems = CreateTotemAssets();
            List<EnemyArchetypeProfileSO> archetypes = CreateEnemyArchetypeAssets(skillCards);
            List<ThemeProfileSO> themes = CreateThemeProfiles();
            List<CharacterPresetSO> presets = CreateCharacterPresetAssets();
            CreateItemAssets();
            ConfigureGameConfig(config, skillCards, totems, archetypes, themes);

            CombatCardView cardPrefab = GetOrCreateCombatCardPrefab();
            GameObject playerHubPrefab = GetOrCreateHubPlayerPrefab(materials, presets);
            Dictionary<string, GameObject> npcPrefabs = GetOrCreateNpcPrefabs(materials);
            GameObject portalPrefab = GetOrCreatePortalPrefab(materials);
            GameObject combatPlayerPrefab = GetOrCreateCombatPlayerPrefab(materials);
            GameObject combatEnemyPrefab = GetOrCreateCombatEnemyPrefab(materials);
            GameObject combatStagePrefab = GetOrCreateCombatStagePrefab(materials);

            CreateMainMenuScene(config, materials);
            CreateHubScene(config, materials, playerHubPrefab, npcPrefabs, portalPrefab, dialogues);
            CreateCombatScene(config, skillCards, cardPrefab, combatStagePrefab, combatPlayerPrefab, combatEnemyPrefab);
            ApplyBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                "Assets/Scenes",
                "Assets/Scripts/Systems",
                "Assets/Scripts/Hub",
                "Assets/Scripts/Combat",
                "Assets/Scripts/UI",
                "Assets/Scripts/Data",
                "Assets/ScriptableObjects",
                "Assets/ScriptableObjects/Dialogue",
                "Assets/ScriptableObjects/Cards",
                "Assets/ScriptableObjects/Items",
                "Assets/ScriptableObjects/Totems",
                "Assets/ScriptableObjects/Enemies",
                "Assets/ScriptableObjects/Themes",
                "Assets/ScriptableObjects/CharacterPresets",
                "Assets/Prefabs",
                "Assets/Prefabs/Player",
                "Assets/Prefabs/NPCs",
                "Assets/Prefabs/Portals",
                "Assets/Prefabs/UI",
                "Assets/Prefabs/Combat",
                "Assets/Materials",
                "Assets/VFX",
            };

            foreach (string dir in dirs)
            {
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
            }
        }

        private static Dictionary<string, Material> CreateMaterialLibrary()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            Dictionary<string, Material> map = new();
            map["HubNeutral"] = GetOrCreateMaterial("Assets/Materials/M_Hub_Neutral.mat", shader, new Color(0.17f, 0.17f, 0.2f), new Color(0f, 0f, 0f));
            map["HubRadiant"] = GetOrCreateMaterial("Assets/Materials/M_Hub_Radiant.mat", shader, new Color(0.31f, 0.28f, 0.18f), new Color(0.14f, 0.1f, 0.03f));
            map["HubProfane"] = GetOrCreateMaterial("Assets/Materials/M_Hub_Profane.mat", shader, new Color(0.24f, 0.1f, 0.13f), new Color(0.12f, 0.01f, 0.03f));

            map["PlayerBody"] = GetOrCreateMaterial("Assets/Materials/M_Player_Body.mat", shader, new Color(0.46f, 0.44f, 0.49f), new Color(0f, 0f, 0f));
            map["PlayerHair"] = GetOrCreateMaterial("Assets/Materials/M_Player_Hair.mat", shader, new Color(0.09f, 0.08f, 0.1f), new Color(0f, 0f, 0f));

            map["Greed"] = GetOrCreateMaterial("Assets/Materials/M_NPC_Greed.mat", shader, new Color(0.44f, 0.35f, 0.17f), new Color(0.03f, 0.02f, 0f));
            map["Wrath"] = GetOrCreateMaterial("Assets/Materials/M_NPC_Wrath.mat", shader, new Color(0.4f, 0.12f, 0.12f), new Color(0.06f, 0f, 0f));
            map["Pride"] = GetOrCreateMaterial("Assets/Materials/M_NPC_Pride.mat", shader, new Color(0.22f, 0.17f, 0.34f), new Color(0.01f, 0f, 0.06f));
            map["Lust"] = GetOrCreateMaterial("Assets/Materials/M_NPC_Lust.mat", shader, new Color(0.42f, 0.2f, 0.28f), new Color(0.05f, 0f, 0.02f));

            map["Portal"] = GetOrCreateMaterial("Assets/Materials/M_Portal.mat", shader, new Color(0.11f, 0.26f, 0.28f), new Color(0f, 0.05f, 0.06f));
            map["CombatStage"] = GetOrCreateMaterial("Assets/Materials/M_Combat_Stage.mat", shader, new Color(0.15f, 0.15f, 0.18f), new Color(0f, 0f, 0f));
            map["CombatPlayer"] = GetOrCreateMaterial("Assets/Materials/M_Combat_Player.mat", shader, new Color(0.29f, 0.34f, 0.43f), new Color(0f, 0f, 0f));
            map["CombatEnemy"] = GetOrCreateMaterial("Assets/Materials/M_Combat_Enemy.mat", shader, new Color(0.34f, 0.14f, 0.14f), new Color(0.03f, 0f, 0f));

            return map;
        }

        private static Material GetOrCreateMaterial(string path, Shader shader, Color baseColor, Color emissionColor)
        {
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            Material material = existing ?? new Material(shader) { name = Path.GetFileNameWithoutExtension(path) };
            if (material.shader != shader)
            {
                material.shader = shader;
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", baseColor);
            }
            else if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", baseColor);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emissionColor);
            }

            if (existing == null)
            {
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                EditorUtility.SetDirty(material);
            }

            return material;
        }

        private static GameConfigSO GetOrCreateGameConfig()
        {
            GameConfigSO existing = AssetDatabase.LoadAssetAtPath<GameConfigSO>(ConfigPath);
            if (existing != null)
            {
                return existing;
            }

            GameConfigSO created = ScriptableObject.CreateInstance<GameConfigSO>();
            AssetDatabase.CreateAsset(created, ConfigPath);
            return created;
        }

        private static Dictionary<string, DialogueNodeSO> CreateDialogueAssets()
        {
            Dictionary<string, DialogueNodeSO> map = new();
            map["Greed"] = CreateSingleNodeDialogue(
                "Assets/ScriptableObjects/Dialogue/NPC_Greed.asset",
                "Greed",
                "Every debt is sacred. What do you offer?",
                new[]
                {
                    ("I offer restraint.", 4, "", "greed_restrained"),
                    ("I offer appetite.", -4, "", "greed_indulged"),
                });

            map["Wrath"] = CreateSingleNodeDialogue(
                "Assets/ScriptableObjects/Dialogue/NPC_Wrath.asset",
                "Wrath",
                "Mercy is a delayed cruelty.",
                new[]
                {
                    ("I stay my hand.", 4, "", "wrath_stilled"),
                    ("I strike first.", -4, "", "wrath_unleashed"),
                });

            map["Pride"] = CreateSingleNodeDialogue(
                "Assets/ScriptableObjects/Dialogue/NPC_Pride.asset",
                "Pride",
                "Bow to nothing, and nothing bows to you.",
                new[]
                {
                    ("I kneel for purpose.", 3, "", "pride_bent"),
                    ("I kneel for no one.", -3, "", "pride_unbent"),
                });

            map["Lust"] = CreateSingleNodeDialogue(
                "Assets/ScriptableObjects/Dialogue/NPC_Lust.asset",
                "Lust",
                "Desire can be devotion, or ruin. Which do you seek?",
                new[]
                {
                    ("Devotion with restraint.", 3, "", "lust_restrained"),
                    ("Ruin without apology.", -3, "", "lust_unbound"),
                });

            return map;
        }

        private static DialogueNodeSO CreateSingleNodeDialogue(
            string path,
            string speaker,
            string line,
            (string text, int alignmentDelta, string requiredFlag, string grantedFlag)[] choices)
        {
            DialogueNodeSO existing = AssetDatabase.LoadAssetAtPath<DialogueNodeSO>(path);
            DialogueNodeSO node = existing != null ? existing : ScriptableObject.CreateInstance<DialogueNodeSO>();

            SerializedObject so = new(node);
            so.FindProperty("speakerName").stringValue = speaker;
            so.FindProperty("text").stringValue = line;
            SerializedProperty choicesProp = so.FindProperty("choices");
            choicesProp.arraySize = choices.Length;

            for (int i = 0; i < choices.Length; i++)
            {
                SerializedProperty element = choicesProp.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("choiceText").stringValue = choices[i].text;
                element.FindPropertyRelative("alignmentDelta").intValue = choices[i].alignmentDelta;
                element.FindPropertyRelative("requiredFlag").stringValue = choices[i].requiredFlag;
                element.FindPropertyRelative("grantedFlag").stringValue = choices[i].grantedFlag;
                element.FindPropertyRelative("nextNode").objectReferenceValue = null;
                element.FindPropertyRelative("endsDialogue").boolValue = true;
            }

            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
            {
                AssetDatabase.CreateAsset(node, path);
            }
            else
            {
                EditorUtility.SetDirty(node);
            }

            return node;
        }

        private static List<CardDefinitionSO> CreateCardAssets()
        {
            List<CardDefinitionSO> cards = new();
            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Pride_MirrorVow.asset",
                "skill.pride.mirror_vow",
                "Mirror Vow",
                "Pride amplifies the edge of your hand.",
                4,
                SinTag.Pride,
                SkillRoleTag.Offense,
                SkillRarity.Rare,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.AddPercentDamage, percentValue: 0.30f),
                    Effect(SkillEffectType.GrantCritChance, percentValue: 12f),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Pride_UnbentGlass.asset",
                "skill.pride.unbent_glass",
                "Unbent Glass",
                "Deflects intent while preserving momentum.",
                0,
                SinTag.Pride,
                SkillRoleTag.Control,
                SkillRarity.Common,
                OverlayTargetRule.PairOnly,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.GainShield, flatValue: 8),
                    Effect(SkillEffectType.EnemyDamageDownPercent, percentValue: 0.15f),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Wrath_CinderLunge.asset",
                "skill.wrath.cinder_lunge",
                "Cinder Lunge",
                "Violent force without restraint.",
                6,
                SinTag.Wrath,
                SkillRoleTag.Offense,
                SkillRarity.Common,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.AddFlatDamage, flatValue: 7),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Wrath_BloodPrice.asset",
                "skill.wrath.blood_price",
                "Blood Price",
                "Push for a decisive blow.",
                5,
                SinTag.Wrath,
                SkillRoleTag.Offense,
                SkillRarity.Epic,
                OverlayTargetRule.ThreeKindOnly,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.AddPercentDamage, percentValue: 0.55f),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Greed_GildedDraw.asset",
                "skill.greed.gilded_draw",
                "Gilded Draw",
                "Convert pressure into card advantage.",
                0,
                SinTag.Greed,
                SkillRoleTag.Economy,
                SkillRarity.Rare,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.DrawCards, flatValue: 1),
                    Effect(SkillEffectType.CreateRandomNormalCardToDiscard, flatValue: 1),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Greed_LedgerTax.asset",
                "skill.greed.ledger_tax",
                "Ledger Tax",
                "Force hesitation and steal tempo.",
                0,
                SinTag.Greed,
                SkillRoleTag.Control,
                SkillRarity.Common,
                OverlayTargetRule.TwoPairOnly,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.EnemyDamageDownFlat, flatValue: 4),
                    Effect(SkillEffectType.DrawCards, flatValue: 1),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Envy_StolenLine.asset",
                "skill.envy.stolen_line",
                "Stolen Line",
                "Borrow forbidden technique for later.",
                0,
                SinTag.Envy,
                SkillRoleTag.Economy,
                SkillRarity.Rare,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.CreateRandomSkillCardToDiscard, flatValue: 1),
                    Effect(SkillEffectType.AddFlatDamage, flatValue: 3),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Envy_MimicVein.asset",
                "skill.envy.mimic_vein",
                "Mimic Vein",
                "Copy patterns and corrupt their edge.",
                2,
                SinTag.Envy,
                SkillRoleTag.Control,
                SkillRarity.Common,
                OverlayTargetRule.FlushOnly,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.AddPercentDamage, percentValue: 0.20f),
                    Effect(SkillEffectType.EnemyDamageDownFlat, flatValue: 3),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Sloth_SepulcherGuard.asset",
                "skill.sloth.sepulcher_guard",
                "Sepulcher Guard",
                "Slow defense that refuses to crack.",
                0,
                SinTag.Sloth,
                SkillRoleTag.Sustain,
                SkillRarity.Common,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.GainShield, flatValue: 10),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Sloth_DelayedJudgment.asset",
                "skill.sloth.delayed_judgment",
                "Delayed Judgment",
                "Measured pressure with steady setup.",
                3,
                SinTag.Sloth,
                SkillRoleTag.Economy,
                SkillRarity.Rare,
                OverlayTargetRule.FullHouseOnly,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.DrawCards, flatValue: 2),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Gluttony_ConsumeEmbers.asset",
                "skill.gluttony.consume_embers",
                "Consume Embers",
                "Burn resources to sustain your body.",
                3,
                SinTag.Gluttony,
                SkillRoleTag.Sustain,
                SkillRarity.Common,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.Heal, flatValue: 6),
                    Effect(SkillEffectType.AddFlatDamage, flatValue: 4),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Gluttony_Overfeed.asset",
                "skill.gluttony.overfeed",
                "Overfeed",
                "Stuff the ledger with expendable fragments.",
                0,
                SinTag.Gluttony,
                SkillRoleTag.Economy,
                SkillRarity.Rare,
                OverlayTargetRule.StraightOnly,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.CreateRandomNormalCardToDiscard, flatValue: 2),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Lust_SirenVeil.asset",
                "skill.lust.siren_veil",
                "Siren Veil",
                "Distract and redirect enemy intent.",
                1,
                SinTag.Lust,
                SkillRoleTag.Control,
                SkillRarity.Rare,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    Effect(SkillEffectType.EnemyDamageDownPercent, percentValue: 0.25f),
                    Effect(SkillEffectType.DrawCards, flatValue: 1),
                }));

            cards.Add(CreateSkillCard(
                "Assets/ScriptableObjects/Cards/Skill_Lust_BlackRecall.asset",
                "skill.lust.black_recall",
                "Black Recall",
                "A forbidden sigil that tears you from the field.",
                0,
                SinTag.Lust,
                SkillRoleTag.Economy,
                SkillRarity.Legendary,
                OverlayTargetRule.Any,
                false,
                true,
                new[]
                {
                    Effect(SkillEffectType.GainShield, flatValue: 4),
                },
                true));

            return cards;
        }

        private static CardDefinitionSO CreateSkillCard(
            string path,
            string id,
            string displayName,
            string description,
            int damage,
            SinTag sinTag,
            SkillRoleTag roleTag,
            SkillRarity rarity,
            OverlayTargetRule overlayRule,
            bool retain,
            bool exhaust,
            SkillCardEffectData[] effects,
            bool rareRecall = false)
        {
            CardDefinitionSO existing = AssetDatabase.LoadAssetAtPath<CardDefinitionSO>(path);
            CardDefinitionSO card = existing != null ? existing : ScriptableObject.CreateInstance<CardDefinitionSO>();

            card.ConfigureAsSkillAdvanced(
                id,
                displayName,
                description,
                damage,
                sinTag,
                roleTag,
                rarity,
                overlayRule,
                retain,
                exhaust,
                effects);

            SerializedObject so = new(card);
            so.FindProperty("isRareRecallItem").boolValue = rareRecall;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
            {
                AssetDatabase.CreateAsset(card, path);
            }
            else
            {
                EditorUtility.SetDirty(card);
            }

            return card;
        }

        private static SkillCardEffectData Effect(
            SkillEffectType effectType,
            int flatValue = 0,
            float percentValue = 0f,
            int durationTurns = 0)
        {
            return new SkillCardEffectData
            {
                effectType = effectType,
                flatValue = flatValue,
                percentValue = percentValue,
                durationTurns = durationTurns,
            };
        }

        private static List<TotemDefinitionSO> CreateTotemAssets()
        {
            List<TotemDefinitionSO> totems = new();
            totems.Add(CreateTotem(
                "Assets/ScriptableObjects/Totems/Totem_ReliquaryOfAsh.asset",
                "totem.reliquary_of_ash",
                "Reliquary of Ash",
                "End of your turn: create 1 random normal card in discard.",
                TotemTone.Holy,
                TotemEffectType.AddRandomNormalToDiscardEndPlayerTurn,
                1));
            totems.Add(CreateTotem(
                "Assets/ScriptableObjects/Totems/Totem_ProfaneTestament.asset",
                "totem.profane_testament",
                "Profane Testament",
                "First Pair each turn creates 1 random skill in discard.",
                TotemTone.Demonic,
                TotemEffectType.PairCreatesRandomSkillToDiscard,
                1));
            totems.Add(CreateTotem(
                "Assets/ScriptableObjects/Totems/Totem_ChoirCoil.asset",
                "totem.choir_coil",
                "Choir Coil",
                "Ace draw trigger gains +1 additional draw.",
                TotemTone.Holy,
                TotemEffectType.ExtraAceBonusDraw,
                1));
            return totems;
        }

        private static TotemDefinitionSO CreateTotem(
            string path,
            string id,
            string name,
            string description,
            TotemTone tone,
            TotemEffectType effectType,
            int flatValue)
        {
            TotemDefinitionSO existing = AssetDatabase.LoadAssetAtPath<TotemDefinitionSO>(path);
            TotemDefinitionSO totem = existing != null ? existing : ScriptableObject.CreateInstance<TotemDefinitionSO>();

            SerializedObject so = new(totem);
            so.FindProperty("totemId").stringValue = id;
            so.FindProperty("displayName").stringValue = name;
            so.FindProperty("description").stringValue = description;
            so.FindProperty("tone").enumValueIndex = (int)tone;
            so.FindProperty("effectType").enumValueIndex = (int)effectType;
            so.FindProperty("flatValue").intValue = flatValue;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
            {
                AssetDatabase.CreateAsset(totem, path);
            }
            else
            {
                EditorUtility.SetDirty(totem);
            }

            return totem;
        }

        private static List<EnemyArchetypeProfileSO> CreateEnemyArchetypeAssets(List<CardDefinitionSO> skills)
        {
            List<CardDefinitionSO> safeSkills = skills != null ? new List<CardDefinitionSO>(skills) : new List<CardDefinitionSO>();
            List<EnemyArchetypeProfileSO> profiles = new();
            profiles.Add(CreateEnemyArchetype(
                "Assets/ScriptableObjects/Enemies/Enemy_PenitentWarden.asset",
                EnemyArchetypeType.PenitentWarden,
                "Penitent Warden",
                "Defensive sentinel using restraint and denial.",
                FilterSkillsForArchetype(safeSkills, SinTag.Pride, SinTag.Sloth),
                aggression: 0.9f,
                sustain: 1.35f,
                control: 1.3f,
                hasPhaseTwo: false));
            profiles.Add(CreateEnemyArchetype(
                "Assets/ScriptableObjects/Enemies/Enemy_ProfaneDuelist.asset",
                EnemyArchetypeType.ProfaneDuelist,
                "Profane Duelist",
                "Fast lethal pressure with explosive overlays.",
                FilterSkillsForArchetype(safeSkills, SinTag.Wrath, SinTag.Greed),
                aggression: 1.45f,
                sustain: 0.8f,
                control: 0.9f,
                hasPhaseTwo: false));
            profiles.Add(CreateEnemyArchetype(
                "Assets/ScriptableObjects/Enemies/Enemy_CovenantSeer.asset",
                EnemyArchetypeType.CovenantSeer,
                "Covenant Seer",
                "Manipulates flow through card generation and intent breaks.",
                FilterSkillsForArchetype(safeSkills, SinTag.Envy, SinTag.Lust),
                aggression: 1.0f,
                sustain: 1.0f,
                control: 1.45f,
                hasPhaseTwo: false));
            profiles.Add(CreateEnemyArchetype(
                "Assets/ScriptableObjects/Enemies/Enemy_CathedralInquisitor.asset",
                EnemyArchetypeType.CathedralInquisitorBoss,
                "Cathedral Inquisitor",
                "Boss profile with broad access to the black ledger.",
                safeSkills,
                aggression: 1.2f,
                sustain: 1.2f,
                control: 1.2f,
                hasPhaseTwo: true,
                phaseThreshold: 0.5f,
                phaseAggressionMultiplier: 1.35f,
                phaseSustainMultiplier: 1.1f,
                phaseControlMultiplier: 1.25f,
                phaseDrawBonus: 1,
                phaseFlatDamageBonus: 4));
            return profiles;
        }

        private static EnemyArchetypeProfileSO CreateEnemyArchetype(
            string path,
            EnemyArchetypeType type,
            string name,
            string description,
            List<CardDefinitionSO> skills,
            float aggression,
            float sustain,
            float control,
            bool hasPhaseTwo,
            float phaseThreshold = 0.5f,
            float phaseAggressionMultiplier = 1.35f,
            float phaseSustainMultiplier = 1.1f,
            float phaseControlMultiplier = 1.25f,
            int phaseDrawBonus = 1,
            int phaseFlatDamageBonus = 4)
        {
            EnemyArchetypeProfileSO existing = AssetDatabase.LoadAssetAtPath<EnemyArchetypeProfileSO>(path);
            EnemyArchetypeProfileSO profile = existing != null ? existing : ScriptableObject.CreateInstance<EnemyArchetypeProfileSO>();
            SerializedObject so = new(profile);
            so.FindProperty("archetypeType").enumValueIndex = (int)type;
            so.FindProperty("displayName").stringValue = name;
            so.FindProperty("description").stringValue = description;
            so.FindProperty("aggressionWeight").floatValue = aggression;
            so.FindProperty("sustainWeight").floatValue = sustain;
            so.FindProperty("controlWeight").floatValue = control;
            so.FindProperty("hasPhaseTwo").boolValue = hasPhaseTwo;
            so.FindProperty("phaseTwoHealthThresholdNormalized").floatValue = Mathf.Clamp01(phaseThreshold);
            so.FindProperty("phaseTwoAggressionMultiplier").floatValue = Mathf.Max(0.1f, phaseAggressionMultiplier);
            so.FindProperty("phaseTwoSustainMultiplier").floatValue = Mathf.Max(0.1f, phaseSustainMultiplier);
            so.FindProperty("phaseTwoControlMultiplier").floatValue = Mathf.Max(0.1f, phaseControlMultiplier);
            so.FindProperty("phaseTwoDrawBonus").intValue = Mathf.Max(0, phaseDrawBonus);
            so.FindProperty("phaseTwoFlatDamageBonus").intValue = Mathf.Max(0, phaseFlatDamageBonus);

            SerializedProperty skillCards = so.FindProperty("skillCards");
            skillCards.arraySize = skills.Count;
            for (int i = 0; i < skills.Count; i++)
            {
                skillCards.GetArrayElementAtIndex(i).objectReferenceValue = skills[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
            {
                AssetDatabase.CreateAsset(profile, path);
            }
            else
            {
                EditorUtility.SetDirty(profile);
            }

            return profile;
        }

        private static List<CardDefinitionSO> FilterSkillsForArchetype(
            IReadOnlyList<CardDefinitionSO> source,
            SinTag primary,
            SinTag secondary)
        {
            List<CardDefinitionSO> filtered = new();
            if (source != null)
            {
                for (int i = 0; i < source.Count; i++)
                {
                    CardDefinitionSO skill = source[i];
                    if (skill == null || !skill.IsSkillCard)
                    {
                        continue;
                    }

                    if (skill.Sin == primary || skill.Sin == secondary)
                    {
                        filtered.Add(skill);
                    }
                }
            }

            if (filtered.Count == 0 && source != null)
            {
                for (int i = 0; i < source.Count; i++)
                {
                    if (source[i] != null)
                    {
                        filtered.Add(source[i]);
                    }
                }
            }

            return filtered;
        }

        private static List<ThemeProfileSO> CreateThemeProfiles()
        {
            List<ThemeProfileSO> profiles = new();
            profiles.Add(CreateThemeProfile(
                "Assets/ScriptableObjects/Themes/Theme_ColdCathedral.asset",
                "theme.cold_cathedral",
                "Cold Cathedral",
                new Color(0.09f, 0.1f, 0.12f, 1f),
                new Color(0.71f, 0.79f, 0.84f, 1f),
                1.05f,
                new Color(0.2f, 0.23f, 0.27f, 1f),
                new Color(0.67f, 0.8f, 0.86f, 1f)));
            profiles.Add(CreateThemeProfile(
                "Assets/ScriptableObjects/Themes/Theme_WarmCandlelit.asset",
                "theme.warm_candlelit",
                "Warm Candlelit Cathedral",
                new Color(0.13f, 0.11f, 0.09f, 1f),
                new Color(0.94f, 0.78f, 0.59f, 1f),
                1.0f,
                new Color(0.34f, 0.24f, 0.17f, 1f),
                new Color(0.92f, 0.7f, 0.45f, 1f)));
            profiles.Add(CreateThemeProfile(
                "Assets/ScriptableObjects/Themes/Theme_ProfaneCathedral.asset",
                "theme.profane_cathedral",
                "Profane Cathedral",
                new Color(0.1f, 0.06f, 0.08f, 1f),
                new Color(0.86f, 0.58f, 0.66f, 1f),
                1.15f,
                new Color(0.38f, 0.13f, 0.18f, 1f),
                new Color(0.88f, 0.31f, 0.42f, 1f)));
            return profiles;
        }

        private static ThemeProfileSO CreateThemeProfile(
            string path,
            string profileId,
            string displayName,
            Color ambientLight,
            Color directionalLightColor,
            float directionalIntensity,
            Color environmentTint,
            Color uiAccent)
        {
            ThemeProfileSO existing = AssetDatabase.LoadAssetAtPath<ThemeProfileSO>(path);
            ThemeProfileSO profile = existing != null ? existing : ScriptableObject.CreateInstance<ThemeProfileSO>();
            SerializedObject so = new(profile);
            so.FindProperty("profileId").stringValue = profileId;
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("ambientLight").colorValue = ambientLight;
            so.FindProperty("directionalLightColor").colorValue = directionalLightColor;
            so.FindProperty("directionalLightIntensity").floatValue = directionalIntensity;
            so.FindProperty("environmentTint").colorValue = environmentTint;
            so.FindProperty("uiAccent").colorValue = uiAccent;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
            {
                AssetDatabase.CreateAsset(profile, path);
            }
            else
            {
                EditorUtility.SetDirty(profile);
            }

            return profile;
        }

        private static void ConfigureGameConfig(
            GameConfigSO config,
            List<CardDefinitionSO> skillCards,
            List<TotemDefinitionSO> totems,
            List<EnemyArchetypeProfileSO> archetypes,
            List<ThemeProfileSO> themes)
        {
            config.startingHandSize = 9;
            config.normalCardsPerPlay = 5;
            config.drawPerTurn = 1;
            config.aceBonusDraw = 1;
            config.allowInCombatReshuffle = false;
            config.fatigueStartsOnEmptyDrawPile = true;
            config.maxMulliganSwapCount = 4;
            config.playerMaxHealth = 100;
            config.enemyMaxHealth = 100;
            config.runChainEncounterCount = 4;
            config.usePokerCombatLoop = true;
            config.handSpacing = 126f;
            config.handArcDegrees = 42f;
            config.skillCardPool = skillCards;
            config.totemPool = totems;
            config.enemyArchetypes = archetypes;
            config.themeProfiles = themes;
            EditorUtility.SetDirty(config);
        }

        private static void CreateItemAssets()
        {
            CreateItem("Assets/ScriptableObjects/Items/Item_PermanentUnlock.asset", "perm.unlock.sigils", "Sanctified Sigils", ItemCategory.PermanentUnlock);
            CreateItem("Assets/ScriptableObjects/Items/Item_Soulbound.asset", "soulbound.chain", "Soulbound Chain", ItemCategory.Soulbound);
            CreateItem("Assets/ScriptableObjects/Items/Item_Contraband.asset", "contraband.embers", "Contraband Embers", ItemCategory.Contraband);
            CreateItem("Assets/ScriptableObjects/Items/Item_CarryInGear.asset", "gear.ration", "Pilgrim Ration", ItemCategory.CarryInGear);
            CreateItem("Assets/ScriptableObjects/Items/Item_QuestToken.asset", "quest.token.choir", "Choir Token", ItemCategory.QuestToken);
        }

        private static List<CharacterPresetSO> CreateCharacterPresetAssets()
        {
            List<CharacterPresetSO> presets = new();
            presets.Add(CreateCharacterPreset(
                "Assets/ScriptableObjects/CharacterPresets/Preset_Penitent.asset",
                "preset.penitent",
                "Penitent",
                "Measured and solemn. A restrained silhouette.",
                BodyType.A,
                0,
                1));
            presets.Add(CreateCharacterPreset(
                "Assets/ScriptableObjects/CharacterPresets/Preset_Wayfarer.asset",
                "preset.wayfarer",
                "Wayfarer",
                "Balanced and practical. Neutral visual weight.",
                BodyType.B,
                1,
                0));
            presets.Add(CreateCharacterPreset(
                "Assets/ScriptableObjects/CharacterPresets/Preset_Oathsworn.asset",
                "preset.oathsworn",
                "Oathsworn",
                "Severe and uncompromising. A darker profile.",
                BodyType.B,
                0,
                2));
            return presets;
        }

        private static void CreateItem(string path, string id, string displayName, ItemCategory category)
        {
            ItemDefinitionSO existing = AssetDatabase.LoadAssetAtPath<ItemDefinitionSO>(path);
            ItemDefinitionSO item = existing != null ? existing : ScriptableObject.CreateInstance<ItemDefinitionSO>();

            SerializedObject so = new(item);
            so.FindProperty("itemId").stringValue = id;
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("category").enumValueIndex = (int)category;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
            {
                AssetDatabase.CreateAsset(item, path);
            }
            else
            {
                EditorUtility.SetDirty(item);
            }
        }

        private static CharacterPresetSO CreateCharacterPreset(
            string path,
            string presetId,
            string displayName,
            string description,
            BodyType bodyType,
            int hairIndex,
            int skinToneIndex)
        {
            CharacterPresetSO existing = AssetDatabase.LoadAssetAtPath<CharacterPresetSO>(path);
            CharacterPresetSO preset = existing != null ? existing : ScriptableObject.CreateInstance<CharacterPresetSO>();

            SerializedObject so = new(preset);
            so.FindProperty("presetId").stringValue = presetId;
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("description").stringValue = description;
            so.FindProperty("bodyType").enumValueIndex = (int)bodyType;
            so.FindProperty("hairIndex").intValue = hairIndex;
            so.FindProperty("skinToneIndex").intValue = skinToneIndex;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
            {
                AssetDatabase.CreateAsset(preset, path);
            }
            else
            {
                EditorUtility.SetDirty(preset);
            }

            return preset;
        }

        private static CombatCardView GetOrCreateCombatCardPrefab()
        {
            CombatCardView existing = AssetDatabase.LoadAssetAtPath<CombatCardView>(CardPrefabPath);
            if (existing != null)
            {
                return existing;
            }

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new("CombatCard", typeof(RectTransform), typeof(Image), typeof(Button), typeof(CombatCardView));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220f, 300f);

            Image image = root.GetComponent<Image>();
            image.color = new Color(0.18f, 0.16f, 0.19f, 0.95f);

            Button button = root.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.32f, 0.26f, 0.34f, 1f);
            button.colors = colors;

            GameObject title = CreateText("Title", root.transform, font, 24, TextAnchor.UpperCenter, new Vector2(0f, -24f), new Vector2(0f, 1f));
            GameObject body = CreateText("Description", root.transform, font, 18, TextAnchor.UpperLeft, new Vector2(0f, -84f), new Vector2(0f, 1f));
            RectTransform bodyRect = body.GetComponent<RectTransform>();
            bodyRect.sizeDelta = new Vector2(188f, 180f);

            SerializedObject so = new(root.GetComponent<CombatCardView>());
            so.FindProperty("titleText").objectReferenceValue = title.GetComponent<Text>();
            so.FindProperty("descriptionText").objectReferenceValue = body.GetComponent<Text>();
            so.FindProperty("playButton").objectReferenceValue = button;
            so.ApplyModifiedPropertiesWithoutUndo();

            CombatCardView prefab = SavePrefab<CombatCardView>(root, CardPrefabPath);
            return prefab;
        }

        private static GameObject GetOrCreateHubPlayerPrefab(Dictionary<string, Material> materials, List<CharacterPresetSO> presets)
        {
            GameObject root = new("Player_Hub");
            root.AddComponent<CharacterController>();
            root.AddComponent<HubPlayerController>();
            root.AddComponent<HubInteractor>();
            CharacterCreatorController creator = root.AddComponent<CharacterCreatorController>();

            GameObject bodyA = CreatePrimitiveChild(PrimitiveType.Capsule, "Body_A", root.transform, new Vector3(0f, 1f, 0f), Vector3.one, materials["PlayerBody"]);
            GameObject bodyB = CreatePrimitiveChild(PrimitiveType.Capsule, "Body_B", root.transform, new Vector3(0f, 1f, 0f), new Vector3(1.08f, 1f, 0.95f), materials["PlayerBody"]);
            GameObject hairShort = CreatePrimitiveChild(PrimitiveType.Sphere, "Hair_Short", root.transform, new Vector3(0f, 1.72f, 0f), new Vector3(0.46f, 0.18f, 0.46f), materials["PlayerHair"]);
            GameObject hairLong = CreatePrimitiveChild(PrimitiveType.Cube, "Hair_Long", root.transform, new Vector3(0f, 1.52f, -0.08f), new Vector3(0.42f, 0.5f, 0.2f), materials["PlayerHair"]);

            RemoveCollider(bodyA);
            RemoveCollider(bodyB);
            RemoveCollider(hairShort);
            RemoveCollider(hairLong);

            SetObjectArrayField(creator, "bodyVariants", new Object[] { bodyA, bodyB });
            SetObjectArrayField(creator, "hairVariants", new Object[] { hairShort, hairLong });
            SetObjectArrayField(creator, "skinRenderers", new Object[] { bodyA.GetComponent<Renderer>(), bodyB.GetComponent<Renderer>() });
            SetObjectArrayField(creator, "presets", presets.ToArray());

            return SavePrefab(root, PlayerHubPrefabPath);
        }

        private static Dictionary<string, GameObject> GetOrCreateNpcPrefabs(Dictionary<string, Material> materials)
        {
            Dictionary<string, GameObject> map = new();
            map["Greed"] = GetOrCreateNpcPrefab(NpcGreedPrefabPath, "NPC_Greed", materials["Greed"]);
            map["Wrath"] = GetOrCreateNpcPrefab(NpcWrathPrefabPath, "NPC_Wrath", materials["Wrath"]);
            map["Pride"] = GetOrCreateNpcPrefab(NpcPridePrefabPath, "NPC_Pride", materials["Pride"]);
            map["Lust"] = GetOrCreateNpcPrefab(NpcLustPrefabPath, "NPC_Lust", materials["Lust"]);
            return map;
        }

        private static GameObject GetOrCreateNpcPrefab(string path, string rootName, Material material)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            root.name = rootName;
            root.transform.localScale = new Vector3(1f, 1.2f, 1f);
            ApplyMaterial(root, material);

            CapsuleCollider capsule = root.GetComponent<CapsuleCollider>();
            if (capsule != null)
            {
                capsule.isTrigger = true;
            }

            root.AddComponent<NpcInteractable>();

            GameObject sigil = CreatePrimitiveChild(PrimitiveType.Cylinder, "Sigil", root.transform, new Vector3(0f, -0.95f, 0f), new Vector3(1.2f, 0.05f, 1.2f), material);
            RemoveCollider(sigil);

            return SavePrefab(root, path);
        }

        private static GameObject GetOrCreatePortalPrefab(Dictionary<string, Material> materials)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            root.name = "Portal_Starter";
            root.transform.localScale = new Vector3(1.2f, 1f, 1.2f);
            ApplyMaterial(root, materials["Portal"]);

            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            root.AddComponent<PortalInteractable>();

            return SavePrefab(root, PortalPrefabPath);
        }

        private static GameObject GetOrCreateCombatStagePrefab(Dictionary<string, Material> materials)
        {
            GameObject stage = GameObject.CreatePrimitive(PrimitiveType.Plane);
            stage.name = "Combat_Stage";
            stage.transform.localScale = new Vector3(1.8f, 1f, 1.4f);
            ApplyMaterial(stage, materials["CombatStage"]);
            return SavePrefab(stage, CombatStagePrefabPath);
        }

        private static GameObject GetOrCreateCombatPlayerPrefab(Dictionary<string, Material> materials)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player_CombatProxy";
            ApplyMaterial(player, materials["CombatPlayer"]);
            return SavePrefab(player, CombatPlayerPrefabPath);
        }

        private static GameObject GetOrCreateCombatEnemyPrefab(Dictionary<string, Material> materials)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            enemy.name = "Enemy_CombatProxy";
            enemy.transform.localScale = new Vector3(1.4f, 2f, 1.4f);
            ApplyMaterial(enemy, materials["CombatEnemy"]);

            EnemyProxyController enemyController = enemy.AddComponent<EnemyProxyController>();
            SetObjectArrayField(enemyController, "flashRenderers", new Object[] { enemy.GetComponent<Renderer>() });
            return SavePrefab(enemy, CombatEnemyPrefabPath);
        }

        private static void CreateHubScene(
            GameConfigSO config,
            Dictionary<string, Material> materials,
            GameObject playerHubPrefab,
            Dictionary<string, GameObject> npcPrefabs,
            GameObject portalPrefab,
            Dictionary<string, DialogueNodeSO> dialogues)
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject mainCamera = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            mainCamera.name = "Main Camera";
            mainCamera.tag = "MainCamera";
            mainCamera.transform.position = new Vector3(0f, 18f, -13f);
            mainCamera.transform.rotation = Quaternion.Euler(52f, 0f, 0f);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Hub_Floor";
            floor.transform.localScale = new Vector3(3f, 1f, 3f);
            ApplyMaterial(floor, materials["HubNeutral"]);

            GameObject bootstrapObject = new("GameBootstrap", typeof(GameBootstrap));
            SetObjectField(bootstrapObject.GetComponent<GameBootstrap>(), "gameConfig", config);

            GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(playerHubPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 0f, 0f);
            HubInteractor interactor = player.GetComponent<HubInteractor>();
            CharacterCreatorController creator = player.GetComponent<CharacterCreatorController>();

            GameObject vcamObject = new("Hub_CameraRig", typeof(CinemachineVirtualCamera));
            CinemachineVirtualCamera vcam = vcamObject.GetComponent<CinemachineVirtualCamera>();
            vcam.Follow = player.transform;
            vcam.LookAt = player.transform;
            vcam.Priority = 20;
            vcam.m_Lens.FieldOfView = 55f;
            vcam.transform.position = new Vector3(0f, 18f, -13f);
            vcam.transform.rotation = Quaternion.Euler(52f, 0f, 0f);

            _ = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Canvas canvas = CreateCanvas("Hub_UI");

            GameObject promptPanel = CreatePanel("InteractionPrompt", canvas.transform, new Vector2(240f, 46f), new Vector2(0.5f, 0f), new Vector2(0f, 36f));
            promptPanel.AddComponent<CanvasGroup>();
            Text promptLabel = CreateText("PromptText", promptPanel.transform, font, 22, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(0.5f, 0.5f)).GetComponent<Text>();
            InteractionPromptView promptView = promptPanel.AddComponent<InteractionPromptView>();
            SetObjectField(promptView, "canvasGroup", promptPanel.GetComponent<CanvasGroup>());
            SetObjectField(promptView, "promptText", promptLabel);
            interactor.Configure(promptView);

            GameObject dialoguePanel = CreatePanel("DialoguePanel", canvas.transform, new Vector2(860f, 280f), new Vector2(0.5f, 0f), new Vector2(0f, 170f));
            dialoguePanel.AddComponent<CanvasGroup>();
            Text speaker = CreateText("Speaker", dialoguePanel.transform, font, 24, TextAnchor.UpperLeft, new Vector2(20f, -20f), new Vector2(0f, 1f)).GetComponent<Text>();
            Text line = CreateText("Line", dialoguePanel.transform, font, 20, TextAnchor.UpperLeft, new Vector2(20f, -62f), new Vector2(0f, 1f)).GetComponent<Text>();
            line.rectTransform.sizeDelta = new Vector2(820f, 120f);

            GameObject choicesRoot = new("Choices", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choicesRoot.transform.SetParent(dialoguePanel.transform, false);
            RectTransform choicesRect = choicesRoot.GetComponent<RectTransform>();
            choicesRect.anchorMin = new Vector2(0f, 0f);
            choicesRect.anchorMax = new Vector2(1f, 0f);
            choicesRect.pivot = new Vector2(0.5f, 0f);
            choicesRect.anchoredPosition = new Vector2(0f, 12f);
            choicesRect.sizeDelta = new Vector2(-30f, 96f);

            Button choiceTemplate = CreateButton("ChoiceTemplate", choicesRoot.transform, font, "Choice", Vector2.zero, new Vector2(1f, 0.5f));
            choiceTemplate.GetComponent<RectTransform>().sizeDelta = new Vector2(-20f, 30f);

            DialogueUIController dialogueUI = dialoguePanel.AddComponent<DialogueUIController>();
            SetObjectField(dialogueUI, "root", dialoguePanel.GetComponent<CanvasGroup>());
            SetObjectField(dialogueUI, "speakerText", speaker);
            SetObjectField(dialogueUI, "bodyText", line);
            SetObjectField(dialogueUI, "choicesContainer", choicesRoot.transform);
            SetObjectField(dialogueUI, "choiceButtonPrefab", choiceTemplate);

            GameObject dialogueRunnerObj = new("DialogueRunner", typeof(DialogueRunner));
            DialogueRunner dialogueRunner = dialogueRunnerObj.GetComponent<DialogueRunner>();
            dialogueRunner.Configure(dialogueUI);

            SpawnNpc(npcPrefabs["Greed"], "greed", new Vector3(-6f, 0.1f, 3f), dialogues["Greed"], dialogueRunner);
            SpawnNpc(npcPrefabs["Wrath"], "wrath", new Vector3(6f, 0.1f, 3f), dialogues["Wrath"], dialogueRunner);
            SpawnNpc(npcPrefabs["Pride"], "pride", new Vector3(-6f, 0.1f, -3f), dialogues["Pride"], dialogueRunner);
            SpawnNpc(npcPrefabs["Lust"], "lust", new Vector3(6f, 0.1f, -3f), dialogues["Lust"], dialogueRunner);

            GameObject portal = (GameObject)PrefabUtility.InstantiatePrefab(portalPrefab);
            portal.name = "Portal_Starter";
            portal.transform.position = new Vector3(0f, 1f, 9f);
            PortalInteractable portalInteractable = portal.GetComponent<PortalInteractable>();
            portalInteractable.Configure("Combat_Sandbox", string.Empty, false, AlignmentTier.Neutral);

            GameObject variantNeutral = CreateVariantGroup("Variant_Neutral", materials["HubNeutral"], new Vector3(-2f, 0.4f, 10f));
            GameObject variantRadiant = CreateVariantGroup("Variant_Radiant", materials["HubRadiant"], new Vector3(0f, 0.4f, 10f));
            GameObject variantProfane = CreateVariantGroup("Variant_Profane", materials["HubProfane"], new Vector3(2f, 0.4f, 10f));

            GameObject ppNeutralObj = new("PP_Neutral", typeof(Volume));
            GameObject ppRadiantObj = new("PP_Radiant", typeof(Volume));
            GameObject ppProfaneObj = new("PP_Profane", typeof(Volume));
            ppNeutralObj.GetComponent<Volume>().isGlobal = true;
            ppRadiantObj.GetComponent<Volume>().isGlobal = true;
            ppProfaneObj.GetComponent<Volume>().isGlobal = true;

            HubVariantController variantController = new GameObject("HubVariantController", typeof(HubVariantController)).GetComponent<HubVariantController>();
            SetObjectField(variantController, "variantNeutral", variantNeutral);
            SetObjectField(variantController, "variantRadiant", variantRadiant);
            SetObjectField(variantController, "variantProfane", variantProfane);
            SetObjectField(variantController, "ppNeutral", ppNeutralObj.GetComponent<Volume>());
            SetObjectField(variantController, "ppRadiant", ppRadiantObj.GetComponent<Volume>());
            SetObjectField(variantController, "ppProfane", ppProfaneObj.GetComponent<Volume>());
            _ = new GameObject("DevDebugOverlay", typeof(DevDebugOverlay));

            CreateCharacterCreatorPanel(canvas.transform, font, creator);
            SettingsMenuController settingsMenu = CreateSettingsPanel(canvas.transform, font, "HubSettingsPanel", new Vector2(0.5f, 0.5f), Vector2.zero);
            CreatePauseMenu(canvas.transform, font, settingsMenu, false, "HubPauseMenu", new Vector2(0.5f, 0.5f), Vector2.zero);

            EditorSceneManager.SaveScene(scene, HubScenePath);
        }

        private static void SpawnNpc(GameObject prefab, string npcId, Vector3 position, DialogueNodeSO dialogue, DialogueRunner runner)
        {
            GameObject npc = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            npc.transform.position = position;
            NpcInteractable interactable = npc.GetComponent<NpcInteractable>();
            interactable.Configure(npcId, dialogue, runner);
        }

        private static GameObject CreateVariantGroup(string name, Material material, Vector3 anchor)
        {
            GameObject root = new(name);
            GameObject pillarLeft = CreatePrimitiveChild(PrimitiveType.Cube, "Pillar_Left", root.transform, anchor + new Vector3(-1.6f, 1f, 0f), new Vector3(0.6f, 2f, 0.6f), material);
            GameObject pillarCenter = CreatePrimitiveChild(PrimitiveType.Cube, "Pillar_Center", root.transform, anchor + new Vector3(0f, 1.2f, 0f), new Vector3(0.8f, 2.4f, 0.8f), material);
            GameObject pillarRight = CreatePrimitiveChild(PrimitiveType.Cube, "Pillar_Right", root.transform, anchor + new Vector3(1.6f, 1f, 0f), new Vector3(0.6f, 2f, 0.6f), material);
            RemoveCollider(pillarLeft);
            RemoveCollider(pillarCenter);
            RemoveCollider(pillarRight);
            return root;
        }

        private static void CreateCharacterCreatorPanel(Transform canvasRoot, Font font, CharacterCreatorController controller)
        {
            GameObject panel = CreatePanel("CharacterCreatorPanel", canvasRoot, new Vector2(360f, 520f), new Vector2(1f, 0f), new Vector2(-210f, 230f));
            CreateText("Header", panel.transform, font, 22, TextAnchor.MiddleCenter, new Vector2(0f, -20f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Character Creator";

            Text bodyLabel = CreateText("BodyValue", panel.transform, font, 18, TextAnchor.MiddleCenter, new Vector2(0f, -88f), new Vector2(0.5f, 1f)).GetComponent<Text>();
            Text hairLabel = CreateText("HairValue", panel.transform, font, 18, TextAnchor.MiddleCenter, new Vector2(0f, -170f), new Vector2(0.5f, 1f)).GetComponent<Text>();
            Text skinLabel = CreateText("SkinValue", panel.transform, font, 18, TextAnchor.MiddleCenter, new Vector2(0f, -252f), new Vector2(0.5f, 1f)).GetComponent<Text>();
            Text presetLabel = CreateText("PresetValue", panel.transform, font, 18, TextAnchor.MiddleCenter, new Vector2(0f, -334f), new Vector2(0.5f, 1f)).GetComponent<Text>();

            CreateText("BodyLabel", panel.transform, font, 16, TextAnchor.MiddleCenter, new Vector2(0f, -60f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Body";
            CreateText("HairLabel", panel.transform, font, 16, TextAnchor.MiddleCenter, new Vector2(0f, -142f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Hair";
            CreateText("SkinLabel", panel.transform, font, 16, TextAnchor.MiddleCenter, new Vector2(0f, -224f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Skin";
            CreateText("PresetLabel", panel.transform, font, 16, TextAnchor.MiddleCenter, new Vector2(0f, -306f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Preset";

            Button bodyPrev = CreateCompactButton("BodyPrev", panel.transform, font, "<", new Vector2(-100f, -88f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));
            Button bodyNext = CreateCompactButton("BodyNext", panel.transform, font, ">", new Vector2(100f, -88f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));
            Button hairPrev = CreateCompactButton("HairPrev", panel.transform, font, "<", new Vector2(-100f, -170f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));
            Button hairNext = CreateCompactButton("HairNext", panel.transform, font, ">", new Vector2(100f, -170f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));
            Button skinPrev = CreateCompactButton("SkinPrev", panel.transform, font, "<", new Vector2(-100f, -252f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));
            Button skinNext = CreateCompactButton("SkinNext", panel.transform, font, ">", new Vector2(100f, -252f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));
            Button presetPrev = CreateCompactButton("PresetPrev", panel.transform, font, "<", new Vector2(-100f, -334f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));
            Button presetNext = CreateCompactButton("PresetNext", panel.transform, font, ">", new Vector2(100f, -334f), new Vector2(0.5f, 1f), new Vector2(42f, 32f));

            Button randomize = CreateButton("Randomize", panel.transform, font, "Randomize", new Vector2(0f, -396f), new Vector2(0.5f, 1f));
            Button preset0 = CreateCompactButton("Preset0", panel.transform, font, "P1", new Vector2(-78f, -446f), new Vector2(0.5f, 1f), new Vector2(52f, 30f));
            Button preset1 = CreateCompactButton("Preset1", panel.transform, font, "P2", new Vector2(0f, -446f), new Vector2(0.5f, 1f), new Vector2(52f, 30f));
            Button preset2 = CreateCompactButton("Preset2", panel.transform, font, "P3", new Vector2(78f, -446f), new Vector2(0.5f, 1f), new Vector2(52f, 30f));

            SetObjectField(controller, "bodyTypeLabel", bodyLabel);
            SetObjectField(controller, "hairStyleLabel", hairLabel);
            SetObjectField(controller, "skinToneLabel", skinLabel);
            SetObjectField(controller, "presetLabel", presetLabel);

            UnityEventTools.AddPersistentListener(bodyPrev.onClick, controller.PreviousBodyType);
            UnityEventTools.AddPersistentListener(bodyNext.onClick, controller.NextBodyType);
            UnityEventTools.AddPersistentListener(hairPrev.onClick, controller.PreviousHairStyle);
            UnityEventTools.AddPersistentListener(hairNext.onClick, controller.NextHairStyle);
            UnityEventTools.AddPersistentListener(skinPrev.onClick, controller.PreviousSkinTone);
            UnityEventTools.AddPersistentListener(skinNext.onClick, controller.NextSkinTone);
            UnityEventTools.AddPersistentListener(presetPrev.onClick, controller.PreviousPreset);
            UnityEventTools.AddPersistentListener(presetNext.onClick, controller.NextPreset);
            UnityEventTools.AddPersistentListener(randomize.onClick, controller.RandomizeAppearance);
            UnityEventTools.AddPersistentListener(preset0.onClick, controller.ApplyPreset0);
            UnityEventTools.AddPersistentListener(preset1.onClick, controller.ApplyPreset1);
            UnityEventTools.AddPersistentListener(preset2.onClick, controller.ApplyPreset2);
        }

        private static void CreateMainMenuScene(GameConfigSO config, Dictionary<string, Material> materials)
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject mainCamera = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            mainCamera.name = "Main Camera";
            mainCamera.tag = "MainCamera";
            mainCamera.transform.position = new Vector3(0f, 12f, -18f);
            mainCamera.transform.rotation = Quaternion.Euler(28f, 0f, 0f);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Menu_Floor";
            floor.transform.localScale = new Vector3(3f, 1f, 3f);
            ApplyMaterial(floor, materials["HubNeutral"]);

            CreatePrimitiveChild(PrimitiveType.Cube, "Menu_Arch_Left", floor.transform, new Vector3(-4f, 1.2f, 6f), new Vector3(1f, 2.4f, 1f), materials["HubProfane"]);
            CreatePrimitiveChild(PrimitiveType.Cube, "Menu_Arch_Right", floor.transform, new Vector3(4f, 1.2f, 6f), new Vector3(1f, 2.4f, 1f), materials["HubRadiant"]);

            GameObject bootstrapObject = new("GameBootstrap", typeof(GameBootstrap));
            SetObjectField(bootstrapObject.GetComponent<GameBootstrap>(), "gameConfig", config);

            _ = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Canvas canvas = CreateCanvas("MainMenu_UI");

            CreateText("Title", canvas.transform, font, 52, TextAnchor.MiddleCenter, new Vector2(0f, -140f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "THE BLACK LEDGER";
            CreateText("Subtitle", canvas.transform, font, 22, TextAnchor.MiddleCenter, new Vector2(0f, -192f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Dark Gothic Roguelike Deckbuilder";

            MainMenuController menuController = new GameObject("MainMenuController", typeof(MainMenuController)).GetComponent<MainMenuController>();
            SettingsMenuController settingsMenu = CreateSettingsPanel(canvas.transform, font, "MainMenuSettingsPanel", new Vector2(0.5f, 0.5f), Vector2.zero);
            SetObjectField(menuController, "settingsMenu", settingsMenu);

            Button startRun = CreateButton("StartRun", canvas.transform, font, "Start Run", new Vector2(0f, -270f), new Vector2(0.5f, 1f));
            Button combatSandbox = CreateButton("CombatSandbox", canvas.transform, font, "Combat Sandbox", new Vector2(0f, -312f), new Vector2(0.5f, 1f));
            Button openSettings = CreateButton("OpenSettings", canvas.transform, font, "Settings", new Vector2(0f, -354f), new Vector2(0.5f, 1f));
            Button quit = CreateButton("Quit", canvas.transform, font, "Quit", new Vector2(0f, -396f), new Vector2(0.5f, 1f));

            UnityEventTools.AddPersistentListener(startRun.onClick, menuController.StartRun);
            UnityEventTools.AddPersistentListener(combatSandbox.onClick, menuController.OpenCombatSandbox);
            UnityEventTools.AddPersistentListener(openSettings.onClick, menuController.OpenSettings);
            UnityEventTools.AddPersistentListener(quit.onClick, menuController.QuitGame);

            GameObject totemPanel = CreatePanel("TotemSelectionPanel", canvas.transform, new Vector2(760f, 400f), new Vector2(0.5f, 0.5f), Vector2.zero);
            totemPanel.SetActive(false);
            CreateText("TotemHeader", totemPanel.transform, font, 26, TextAnchor.MiddleCenter, new Vector2(0f, -34f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Choose One Totem";

            Button totem0 = CreateButton("TotemOption0", totemPanel.transform, font, "Option 1", new Vector2(0f, -112f), new Vector2(0.5f, 1f));
            Button totem1 = CreateButton("TotemOption1", totemPanel.transform, font, "Option 2", new Vector2(0f, -198f), new Vector2(0.5f, 1f));
            Button totem2 = CreateButton("TotemOption2", totemPanel.transform, font, "Option 3", new Vector2(0f, -284f), new Vector2(0.5f, 1f));
            Button cancelTotem = CreateCompactButton("CancelTotem", totemPanel.transform, font, "Cancel", new Vector2(0f, -352f), new Vector2(0.5f, 1f), new Vector2(160f, 34f));

            Text label0 = totem0.GetComponentInChildren<Text>();
            Text label1 = totem1.GetComponentInChildren<Text>();
            Text label2 = totem2.GetComponentInChildren<Text>();
            ConfigureTotemOptionButton(totem0, label0);
            ConfigureTotemOptionButton(totem1, label1);
            ConfigureTotemOptionButton(totem2, label2);

            SetObjectField(menuController, "totemSelectionPanel", totemPanel);
            SetObjectArrayField(menuController, "totemOptionButtons", new Object[] { totem0, totem1, totem2 });
            SetObjectArrayField(menuController, "totemOptionLabels", new Object[] { label0, label1, label2 });

            UnityEventTools.AddPersistentListener(totem0.onClick, menuController.SelectTotemOption0);
            UnityEventTools.AddPersistentListener(totem1.onClick, menuController.SelectTotemOption1);
            UnityEventTools.AddPersistentListener(totem2.onClick, menuController.SelectTotemOption2);
            UnityEventTools.AddPersistentListener(cancelTotem.onClick, menuController.CancelTotemSelection);

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static PauseMenuController CreatePauseMenu(
            Transform canvasRoot,
            Font font,
            SettingsMenuController settingsMenu,
            bool allowReturnToHub,
            string panelName,
            Vector2 anchor,
            Vector2 anchoredPosition)
        {
            GameObject panel = CreatePanel(panelName, canvasRoot, new Vector2(360f, 300f), anchor, anchoredPosition);
            CanvasGroup root = panel.AddComponent<CanvasGroup>();
            CreateText("Header", panel.transform, font, 22, TextAnchor.MiddleCenter, new Vector2(0f, -26f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Paused";

            Button resume = CreateButton("Resume", panel.transform, font, "Resume", new Vector2(0f, -80f), new Vector2(0.5f, 1f));
            Button settings = CreateButton("Settings", panel.transform, font, "Settings", new Vector2(0f, -122f), new Vector2(0.5f, 1f));
            Button returnHub = CreateButton("ReturnHub", panel.transform, font, "Return To Hub", new Vector2(0f, -164f), new Vector2(0.5f, 1f));
            Button mainMenu = CreateButton("MainMenu", panel.transform, font, "Main Menu", new Vector2(0f, -206f), new Vector2(0.5f, 1f));
            Button quit = CreateButton("Quit", panel.transform, font, "Quit", new Vector2(0f, -248f), new Vector2(0.5f, 1f));

            if (!allowReturnToHub)
            {
                returnHub.gameObject.SetActive(false);
            }

            PauseMenuController controller = panel.AddComponent<PauseMenuController>();
            SetObjectField(controller, "root", root);
            SetObjectField(controller, "settingsMenu", settingsMenu);
            SetBoolField(controller, "allowReturnToHub", allowReturnToHub);

            UnityEventTools.AddPersistentListener(resume.onClick, controller.Resume);
            UnityEventTools.AddPersistentListener(settings.onClick, controller.OpenSettings);
            UnityEventTools.AddPersistentListener(returnHub.onClick, controller.ReturnToHub);
            UnityEventTools.AddPersistentListener(mainMenu.onClick, controller.GoToMainMenu);
            UnityEventTools.AddPersistentListener(quit.onClick, controller.QuitGame);

            return controller;
        }

        private static SettingsMenuController CreateSettingsPanel(
            Transform canvasRoot,
            Font font,
            string panelName,
            Vector2 anchor,
            Vector2 anchoredPosition)
        {
            GameObject panel = CreatePanel(panelName, canvasRoot, new Vector2(520f, 430f), anchor, anchoredPosition);
            CanvasGroup root = panel.AddComponent<CanvasGroup>();
            root.alpha = 0f;
            root.interactable = false;
            root.blocksRaycasts = false;
            panel.SetActive(false);

            CreateText("Header", panel.transform, font, 24, TextAnchor.MiddleCenter, new Vector2(0f, -24f), new Vector2(0.5f, 1f)).GetComponent<Text>().text = "Settings";

            Text masterValue = CreateSettingsRow(panel.transform, font, "Master", -90f, out Button masterMinus, out Button masterPlus);
            Text musicValue = CreateSettingsRow(panel.transform, font, "Music", -138f, out Button musicMinus, out Button musicPlus);
            Text sfxValue = CreateSettingsRow(panel.transform, font, "SFX", -186f, out Button sfxMinus, out Button sfxPlus);
            Text qualityValue = CreateSettingsRow(panel.transform, font, "Quality", -234f, out Button qualityMinus, out Button qualityPlus);
            Text resolutionValue = CreateSettingsRow(panel.transform, font, "Resolution", -282f, out Button resolutionMinus, out Button resolutionPlus);

            Text fullscreenLabel = CreateText("FullscreenLabel", panel.transform, font, 18, TextAnchor.MiddleLeft, new Vector2(-210f, -330f), new Vector2(0.5f, 1f)).GetComponent<Text>();
            fullscreenLabel.text = "Fullscreen";
            Text fullscreenValue = CreateText("FullscreenValue", panel.transform, font, 18, TextAnchor.MiddleCenter, new Vector2(20f, -330f), new Vector2(0.5f, 1f)).GetComponent<Text>();
            Button fullscreenToggle = CreateCompactButton("FullscreenToggle", panel.transform, font, "Toggle", new Vector2(176f, -330f), new Vector2(0.5f, 1f), new Vector2(94f, 30f));

            Button reset = CreateCompactButton("ResetDefaults", panel.transform, font, "Defaults", new Vector2(-70f, -382f), new Vector2(0.5f, 1f), new Vector2(120f, 32f));
            Button close = CreateCompactButton("CloseSettings", panel.transform, font, "Close", new Vector2(70f, -382f), new Vector2(0.5f, 1f), new Vector2(120f, 32f));

            SettingsMenuController controller = panel.AddComponent<SettingsMenuController>();
            controller.Configure(root, masterValue, musicValue, sfxValue, qualityValue, resolutionValue, fullscreenValue);

            UnityEventTools.AddPersistentListener(masterMinus.onClick, controller.DecreaseMasterVolume);
            UnityEventTools.AddPersistentListener(masterPlus.onClick, controller.IncreaseMasterVolume);
            UnityEventTools.AddPersistentListener(musicMinus.onClick, controller.DecreaseMusicVolume);
            UnityEventTools.AddPersistentListener(musicPlus.onClick, controller.IncreaseMusicVolume);
            UnityEventTools.AddPersistentListener(sfxMinus.onClick, controller.DecreaseSfxVolume);
            UnityEventTools.AddPersistentListener(sfxPlus.onClick, controller.IncreaseSfxVolume);
            UnityEventTools.AddPersistentListener(qualityMinus.onClick, controller.PreviousQuality);
            UnityEventTools.AddPersistentListener(qualityPlus.onClick, controller.NextQuality);
            UnityEventTools.AddPersistentListener(resolutionMinus.onClick, controller.PreviousResolution);
            UnityEventTools.AddPersistentListener(resolutionPlus.onClick, controller.NextResolution);
            UnityEventTools.AddPersistentListener(fullscreenToggle.onClick, controller.ToggleFullscreen);
            UnityEventTools.AddPersistentListener(reset.onClick, controller.ResetDefaults);
            UnityEventTools.AddPersistentListener(close.onClick, controller.Close);

            return controller;
        }

        private static Text CreateSettingsRow(
            Transform parent,
            Font font,
            string label,
            float yOffset,
            out Button minusButton,
            out Button plusButton)
        {
            Text labelText = CreateText($"{label}Label", parent, font, 18, TextAnchor.MiddleLeft, new Vector2(-210f, yOffset), new Vector2(0.5f, 1f)).GetComponent<Text>();
            labelText.text = label;

            Text valueText = CreateText($"{label}Value", parent, font, 18, TextAnchor.MiddleCenter, new Vector2(20f, yOffset), new Vector2(0.5f, 1f)).GetComponent<Text>();

            minusButton = CreateCompactButton($"{label}Minus", parent, font, "-", new Vector2(132f, yOffset), new Vector2(0.5f, 1f), new Vector2(36f, 30f));
            plusButton = CreateCompactButton($"{label}Plus", parent, font, "+", new Vector2(176f, yOffset), new Vector2(0.5f, 1f), new Vector2(36f, 30f));
            return valueText;
        }

        private static void CreateCombatScene(
            GameConfigSO config,
            List<CardDefinitionSO> cards,
            CombatCardView cardPrefab,
            GameObject combatStagePrefab,
            GameObject combatPlayerPrefab,
            GameObject combatEnemyPrefab)
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject mainCamera = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            mainCamera.name = "Main Camera";
            mainCamera.tag = "MainCamera";
            mainCamera.transform.position = new Vector3(0f, 8f, -12f);
            mainCamera.transform.rotation = Quaternion.Euler(24f, 0f, 0f);

            GameObject bootstrapObject = new("GameBootstrap", typeof(GameBootstrap));
            SetObjectField(bootstrapObject.GetComponent<GameBootstrap>(), "gameConfig", config);

            GameObject stage = (GameObject)PrefabUtility.InstantiatePrefab(combatStagePrefab);
            stage.name = "Combat_Stage";
            stage.transform.position = Vector3.zero;

            GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(combatPlayerPrefab);
            player.name = "Player_Proxy";
            player.transform.position = new Vector3(-3.2f, 1f, 0f);

            GameObject enemy = (GameObject)PrefabUtility.InstantiatePrefab(combatEnemyPrefab);
            enemy.name = "Enemy_Proxy";
            enemy.transform.position = new Vector3(3.2f, 1f, 0f);
            EnemyProxyController enemyController = enemy.GetComponent<EnemyProxyController>();

            GameObject hitPoint = new("EnemyHitPoint");
            hitPoint.transform.SetParent(enemy.transform, false);
            hitPoint.transform.localPosition = new Vector3(0f, 1.2f, 0f);

            _ = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject impulseSourceObj = new("CameraImpulse", typeof(CinemachineImpulseSource));
            CameraShakeHook shakeHook = impulseSourceObj.AddComponent<CameraShakeHook>();
            SetObjectField(shakeHook, "impulseSource", impulseSourceObj.GetComponent<CinemachineImpulseSource>());

            Canvas canvas = CreateCanvas("Combat_UI");

            Text statusText = CreateText("Status", canvas.transform, font, 24, TextAnchor.MiddleCenter, new Vector2(0f, -32f), new Vector2(0.5f, 1f)).GetComponent<Text>();
            statusText.text = "Combat start";
            Text playerStats = CreateText("PlayerStats", canvas.transform, font, 18, TextAnchor.MiddleLeft, new Vector2(18f, -74f), new Vector2(0f, 1f)).GetComponent<Text>();
            playerStats.rectTransform.sizeDelta = new Vector2(760f, 34f);
            Text enemyStats = CreateText("EnemyStats", canvas.transform, font, 18, TextAnchor.MiddleLeft, new Vector2(18f, -106f), new Vector2(0f, 1f)).GetComponent<Text>();
            enemyStats.rectTransform.sizeDelta = new Vector2(760f, 34f);
            Text deckStats = CreateText("DeckStats", canvas.transform, font, 18, TextAnchor.MiddleLeft, new Vector2(18f, -138f), new Vector2(0f, 1f)).GetComponent<Text>();
            deckStats.rectTransform.sizeDelta = new Vector2(900f, 34f);
            Text enemyIntent = CreateText("EnemyIntent", canvas.transform, font, 18, TextAnchor.MiddleLeft, new Vector2(18f, -170f), new Vector2(0f, 1f)).GetComponent<Text>();
            enemyIntent.rectTransform.sizeDelta = new Vector2(900f, 34f);
            GameObject eventLogPanel = CreatePanel("EventLogPanel", canvas.transform, new Vector2(540f, 180f), new Vector2(1f, 1f), new Vector2(-24f, -24f));
            Text eventLogText = CreateText("EventLog", eventLogPanel.transform, font, 14, TextAnchor.UpperLeft, new Vector2(16f, -14f), new Vector2(0f, 1f)).GetComponent<Text>();
            eventLogText.rectTransform.sizeDelta = new Vector2(500f, 152f);
            eventLogText.text = "Event Log\n-";

            GameObject handRootObj = new("HandRoot", typeof(RectTransform));
            handRootObj.transform.SetParent(canvas.transform, false);
            RectTransform handRoot = handRootObj.GetComponent<RectTransform>();
            handRoot.anchorMin = new Vector2(0.5f, 0f);
            handRoot.anchorMax = new Vector2(0.5f, 0f);
            handRoot.pivot = new Vector2(0.5f, 0f);
            handRoot.anchoredPosition = new Vector2(0f, 36f);
            handRoot.sizeDelta = new Vector2(1480f, 360f);

            RectTransform playPoint = CreateAnchorPoint("PlayPoint", canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -24f));
            RectTransform discardPoint = CreateAnchorPoint("DiscardPoint", canvas.transform, new Vector2(1f, 0f), new Vector2(-140f, 72f));

            Button playHandButton = CreateButton("PlayHand", canvas.transform, font, "Play Selected Hand", new Vector2(-240f, 98f), new Vector2(0.5f, 0f));
            Button endTurnButton = CreateButton("EndTurn", canvas.transform, font, "End Turn", new Vector2(0f, 98f), new Vector2(0.5f, 0f));
            Button mulliganButton = CreateButton("Mulligan", canvas.transform, font, "Mulligan Selected", new Vector2(240f, 98f), new Vector2(0.5f, 0f));

            Button returnButton = CreateButton("ReturnToHub", canvas.transform, font, "Return to Hub", new Vector2(0f, -80f), new Vector2(0.5f, 1f));
            returnButton.gameObject.SetActive(false);

            Button debugDeath = CreateButton("DebugDeath", canvas.transform, font, "Sim Death", new Vector2(140f, -80f), new Vector2(0f, 1f));
            Button debugVictory = CreateButton("DebugVictory", canvas.transform, font, "Sim Victory", new Vector2(280f, -80f), new Vector2(0f, 1f));
            Button debugBoss = CreateButton("DebugBoss", canvas.transform, font, "Debug Boss", new Vector2(420f, -80f), new Vector2(0f, 1f));

            CombatHandController handController = new GameObject("CombatHandController", typeof(CombatHandController)).GetComponent<CombatHandController>();
            handController.transform.SetParent(canvas.transform, false);
            handController.Configure(handRoot, playPoint, discardPoint, cardPrefab);

            CombatVfxSpawner vfxSpawner = new GameObject("CombatVfxSpawner", typeof(CombatVfxSpawner)).GetComponent<CombatVfxSpawner>();

            CombatSessionController session = new GameObject("CombatSessionController", typeof(CombatSessionController)).GetComponent<CombatSessionController>();
            session.Configure(
                handController,
                enemyController,
                vfxSpawner,
                shakeHook,
                hitPoint.transform,
                statusText,
                returnButton,
                playHandButton,
                endTurnButton,
                mulliganButton,
                cards);
            SetObjectField(session, "playerStatsText", playerStats);
            SetObjectField(session, "enemyStatsText", enemyStats);
            SetObjectField(session, "deckStatsText", deckStats);
            SetObjectField(session, "enemyIntentText", enemyIntent);
            SetObjectField(session, "eventLogText", eventLogText);
            _ = new GameObject("DevDebugOverlay", typeof(DevDebugOverlay));

            SettingsMenuController settingsMenu = CreateSettingsPanel(canvas.transform, font, "CombatSettingsPanel", new Vector2(0.5f, 0.5f), Vector2.zero);
            CreatePauseMenu(canvas.transform, font, settingsMenu, true, "CombatPauseMenu", new Vector2(0.5f, 0.5f), Vector2.zero);

            UnityEventTools.AddPersistentListener(debugDeath.onClick, session.SimulateDeath);
            UnityEventTools.AddPersistentListener(debugVictory.onClick, session.SimulateVictory);
            UnityEventTools.AddPersistentListener(debugBoss.onClick, session.DebugForceBossProfile);

            EditorSceneManager.SaveScene(scene, CombatScenePath);
        }

        private static void ApplyBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(HubScenePath, true),
                new EditorBuildSettingsScene(CombatScenePath, true),
                new EditorBuildSettingsScene(MainMenuScenePath, true),
            };
        }

        private static Canvas CreateCanvas(string name)
        {
            GameObject canvasObj = new(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 size, Vector2 anchor, Vector2 anchoredPosition)
        {
            GameObject panel = new(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            Image image = panel.GetComponent<Image>();
            image.color = new Color(0.08f, 0.07f, 0.09f, 0.85f);

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return panel;
        }

        private static GameObject CreateText(
            string name,
            Transform parent,
            Font font,
            int size,
            TextAnchor alignment,
            Vector2 anchoredPosition,
            Vector2 anchor)
        {
            GameObject textObj = new(name, typeof(RectTransform), typeof(Text));
            textObj.transform.SetParent(parent, false);

            Text text = textObj.GetComponent<Text>();
            text.font = font;
            text.text = name;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = new Color(0.92f, 0.9f, 0.9f, 1f);

            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(360f, 40f);

            return textObj;
        }

        private static Button CreateButton(string name, Transform parent, Font font, string label, Vector2 anchoredPosition, Vector2 anchor)
        {
            GameObject buttonObj = new(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObj.transform.SetParent(parent, false);
            RectTransform rect = buttonObj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(220f, 32f);

            Image image = buttonObj.GetComponent<Image>();
            image.color = new Color(0.22f, 0.2f, 0.26f, 1f);

            GameObject labelObj = CreateText("Label", buttonObj.transform, font, 18, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(0.5f, 0.5f));
            labelObj.GetComponent<RectTransform>().sizeDelta = rect.sizeDelta;
            labelObj.GetComponent<Text>().text = label;

            return buttonObj.GetComponent<Button>();
        }

        private static Button CreateCompactButton(
            string name,
            Transform parent,
            Font font,
            string label,
            Vector2 anchoredPosition,
            Vector2 anchor,
            Vector2 size)
        {
            Button button = CreateButton(name, parent, font, label, anchoredPosition, anchor);
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.sizeDelta = size;

            Text text = button.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.GetComponent<RectTransform>().sizeDelta = size;
                text.fontSize = Mathf.Clamp(text.fontSize - 2, 12, 28);
            }

            return button;
        }

        private static void ConfigureTotemOptionButton(Button button, Text label)
        {
            if (button == null || label == null)
            {
                return;
            }

            RectTransform rect = button.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(620f, 74f);
            label.rectTransform.sizeDelta = rect.sizeDelta - new Vector2(24f, 16f);
            label.alignment = TextAnchor.MiddleLeft;
            label.fontSize = 15;
        }

        private static RectTransform CreateAnchorPoint(string name, Transform parent, Vector2 anchor, Vector2 anchoredPosition)
        {
            GameObject point = new(name, typeof(RectTransform));
            point.transform.SetParent(parent, false);
            RectTransform rect = point.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(2f, 2f);
            return rect;
        }

        private static GameObject CreatePrimitiveChild(
            PrimitiveType type,
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material)
        {
            GameObject child = GameObject.CreatePrimitive(type);
            child.name = name;
            child.transform.SetParent(parent, false);
            child.transform.localPosition = localPosition;
            child.transform.localScale = localScale;
            ApplyMaterial(child, material);
            return child;
        }

        private static void ApplyMaterial(GameObject target, Material material)
        {
            if (target == null || material == null)
            {
                return;
            }

            Renderer renderer = target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static void RemoveCollider(GameObject target)
        {
            Collider collider = target.GetComponent<Collider>();
            if (collider != null)
            {
                Object.DestroyImmediate(collider);
            }
        }

        private static GameObject SavePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static T SavePrefab<T>(GameObject root, string path) where T : Component
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<T>(path);
        }

        private static void SetObjectField(Object target, string fieldName, Object value)
        {
            SerializedObject so = new(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(target);
            }
        }

        private static void SetObjectArrayField(Object target, string fieldName, Object[] values)
        {
            SerializedObject so = new(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop == null || !prop.isArray)
            {
                return;
            }

            prop.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void SetBoolField(Object target, string fieldName, bool value)
        {
            SerializedObject so = new(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop == null)
            {
                return;
            }

            prop.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }
}
#endif
