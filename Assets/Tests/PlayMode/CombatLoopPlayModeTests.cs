using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BlackLedger.Combat;
using BlackLedger.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BlackLedger.Tests
{
    public sealed class CombatLoopPlayModeTests
    {
        [UnityTest]
        public IEnumerator Mulligan_RespectsMaxSwapCount_AndKeepsHandSize()
        {
            DeckRuntimeState deck = new();
            CombatDeckFactory factory = new();
            List<CardDefinitionSO> skills = new()
            {
                CreateSkill("skill.test.a"),
                CreateSkill("skill.test.b"),
            };

            deck.Initialize(factory.BuildCombatDeck(skills), shuffle: true);
            _ = deck.DrawWithAceBonus(9, 1);
            int originalHand = deck.HandCount;
            List<int> selected = new() { 0, 1, 2, 3, 4, 5 };

            int swapped = deck.MulliganSelected(selected, maxSwapCount: 4);

            Assert.AreEqual(4, swapped);
            Assert.AreEqual(originalHand, deck.HandCount);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Fatigue_OnlyStartsOnEmptyDraw_AndEscalates()
        {
            DeckRuntimeState deck = new();
            FatigueRuntimeService fatigue = new();
            int health = 20;
            int counter = 0;

            deck.Initialize(new List<CardDefinitionSO>(), shuffle: false);
            Assert.IsTrue(fatigue.ShouldApplyFatigue(true, deck));

            int first = fatigue.ApplyFatigue(ref counter, ref health);
            int second = fatigue.ApplyFatigue(ref counter, ref health);
            int third = fatigue.ApplyFatigue(ref counter, ref health);

            Assert.AreEqual(1, first);
            Assert.AreEqual(2, second);
            Assert.AreEqual(3, third);
            Assert.AreEqual(14, health);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TotemRuntime_TriggersPairAndEndTurnEffects()
        {
            DeckRuntimeState playerDeck = new();
            playerDeck.Initialize(new List<CardDefinitionSO>(), shuffle: false);
            CombatDeckFactory deckFactory = new();
            TotemRuntimeService totemRuntime = new();
            List<CardDefinitionSO> skillPool = new()
            {
                CreateSkill("skill.a"),
                CreateSkill("skill.b"),
            };

            TotemDefinitionSO pairTotem = CreateTotem(TotemEffectType.PairCreatesRandomSkillToDiscard, 2);
            bool triggered = totemRuntime.TryApplyPairTrigger(
                pairTotem,
                pairTriggered: true,
                alreadyTriggeredThisTurn: false,
                playerDeck,
                deckFactory,
                skillPool);

            Assert.IsTrue(triggered);
            Assert.AreEqual(2, playerDeck.DiscardPile.Count);

            TotemDefinitionSO endTurnTotem = CreateTotem(TotemEffectType.AddRandomNormalToDiscardEndPlayerTurn, 1);
            int created = totemRuntime.ApplyPlayerEndTurnEffect(endTurnTotem, playerDeck, deckFactory);
            Assert.AreEqual(1, created);
            Assert.AreEqual(3, playerDeck.DiscardPile.Count);
            yield return null;
        }

        private static CardDefinitionSO CreateSkill(string id)
        {
            CardDefinitionSO card = ScriptableObject.CreateInstance<CardDefinitionSO>();
            card.ConfigureAsSkillAdvanced(
                id,
                id,
                id,
                0,
                SinTag.Greed,
                SkillRoleTag.Economy,
                SkillRarity.Common,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    new SkillCardEffectData
                    {
                        effectType = SkillEffectType.CreateRandomNormalCardToDiscard,
                        flatValue = 1,
                    },
                });
            return card;
        }

        private static TotemDefinitionSO CreateTotem(TotemEffectType effectType, int flatValue)
        {
            TotemDefinitionSO totem = ScriptableObject.CreateInstance<TotemDefinitionSO>();
            SetPrivateField(totem, "effectType", effectType);
            SetPrivateField(totem, "flatValue", flatValue);
            return totem;
        }

        private static void SetPrivateField<TTarget, TValue>(TTarget target, string fieldName, TValue value)
        {
            FieldInfo info = typeof(TTarget).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(info, $"Missing private field {fieldName}");
            info.SetValue(target, value);
        }
    }
}
