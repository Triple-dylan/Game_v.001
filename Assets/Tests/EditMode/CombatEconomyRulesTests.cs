using System.Collections.Generic;
using System.Linq;
using BlackLedger.Combat;
using BlackLedger.Data;
using NUnit.Framework;
using UnityEngine;

namespace BlackLedger.Tests
{
    public sealed class CombatEconomyRulesTests
    {
        [Test]
        public void CombatDeckFactory_Builds66Cards_With52PlayingAnd14Skills()
        {
            CombatDeckFactory factory = new();
            List<CardDefinitionSO> skillPool = new()
            {
                CreateSkill("skill.a"),
                CreateSkill("skill.b"),
                CreateSkill("skill.c"),
            };

            List<CardDefinitionSO> deck = factory.BuildCombatDeck(skillPool);

            Assert.AreEqual(66, deck.Count);
            Assert.AreEqual(52, deck.Count(card => card != null && card.IsPlayingCard));
            Assert.AreEqual(14, deck.Count(card => card != null && card.IsSkillCard));
        }

        [Test]
        public void CombatRules_ValidatePlay_RequiresExactlyFiveNormals()
        {
            CombatRulesService rules = new();
            GameConfigSO config = ScriptableObject.CreateInstance<GameConfigSO>();
            config.normalCardsPerPlay = 5;

            List<CardDefinitionSO> fourNormals = new()
            {
                CreatePlayingCard(PlayingCardSuit.Hearts, PlayingCardRank.Two),
                CreatePlayingCard(PlayingCardSuit.Clubs, PlayingCardRank.Three),
                CreatePlayingCard(PlayingCardSuit.Spades, PlayingCardRank.Four),
                CreatePlayingCard(PlayingCardSuit.Diamonds, PlayingCardRank.Five),
            };

            Assert.IsFalse(rules.ValidatePlay(fourNormals, null, config, out _));

            List<CardDefinitionSO> fiveNormals = new(fourNormals)
            {
                CreatePlayingCard(PlayingCardSuit.Hearts, PlayingCardRank.Six),
            };

            Assert.IsTrue(rules.ValidatePlay(fiveNormals, null, config, out _));
            Assert.IsTrue(rules.ValidatePlay(fiveNormals, CreateSkill("skill.overlay"), config, out _));
        }

        [Test]
        public void EnemyDecisionService_SelectsPlayableCandidate_WhenFiveNormalsExist()
        {
            CombatRulesService rules = new();
            EnemyDecisionService service = new(rules);
            GameConfigSO config = ScriptableObject.CreateInstance<GameConfigSO>();
            config.normalCardsPerPlay = 5;

            List<CardDefinitionSO> hand = new()
            {
                CreatePlayingCard(PlayingCardSuit.Hearts, PlayingCardRank.Ten),
                CreatePlayingCard(PlayingCardSuit.Spades, PlayingCardRank.Ten),
                CreatePlayingCard(PlayingCardSuit.Clubs, PlayingCardRank.Three),
                CreatePlayingCard(PlayingCardSuit.Diamonds, PlayingCardRank.Four),
                CreatePlayingCard(PlayingCardSuit.Hearts, PlayingCardRank.Six),
                CreateSkill("skill.extra"),
            };

            EnemyDecisionService.EnemyDecision decision = service.ChooseDecision(hand, config, null);
            Assert.IsTrue(decision.IsPlayable);
            Assert.AreEqual(5, decision.selectedNormalIndices.Count);
        }

        [Test]
        public void DeckRuntimeState_AceDrawChain_AddsBonusDrawPerAce()
        {
            DeckRuntimeState deck = new();
            List<CardDefinitionSO> cards = new()
            {
                CreatePlayingCard(PlayingCardSuit.Hearts, PlayingCardRank.Two),
                CreatePlayingCard(PlayingCardSuit.Hearts, PlayingCardRank.Ace),
                CreatePlayingCard(PlayingCardSuit.Spades, PlayingCardRank.Ace),
            };

            deck.Initialize(cards, shuffle: false);
            int drawn = deck.DrawWithAceBonus(initialDrawCount: 1, aceBonusDrawCount: 1);

            Assert.AreEqual(3, drawn);
            Assert.AreEqual(3, deck.HandCount);
            Assert.AreEqual(0, deck.DrawPileCount);
        }

        private static CardDefinitionSO CreateSkill(string id)
        {
            CardDefinitionSO card = ScriptableObject.CreateInstance<CardDefinitionSO>();
            card.ConfigureAsSkillAdvanced(
                id,
                id,
                "skill",
                0,
                SinTag.Wrath,
                SkillRoleTag.Offense,
                SkillRarity.Common,
                OverlayTargetRule.Any,
                false,
                false,
                new[]
                {
                    new SkillCardEffectData
                    {
                        effectType = SkillEffectType.AddFlatDamage,
                        flatValue = 1,
                    },
                });
            return card;
        }

        private static CardDefinitionSO CreatePlayingCard(PlayingCardSuit suit, PlayingCardRank rank)
        {
            CardDefinitionSO card = ScriptableObject.CreateInstance<CardDefinitionSO>();
            card.ConfigureAsPlayingCard(suit, rank);
            return card;
        }
    }
}
