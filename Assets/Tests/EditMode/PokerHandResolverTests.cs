using System.Collections.Generic;
using BlackLedger.Combat;
using BlackLedger.Data;
using NUnit.Framework;
using UnityEngine;

namespace BlackLedger.Tests
{
    public sealed class PokerHandResolverTests
    {
        [Test]
        public void PairOfThrees_UsesBasePairDamage()
        {
            GameConfigSO config = CreateConfig();
            List<CardDefinitionSO> hand = new()
            {
                MakeCard(PlayingCardRank.Three, PlayingCardSuit.Hearts),
                MakeCard(PlayingCardRank.Three, PlayingCardSuit.Spades),
                MakeCard(PlayingCardRank.Seven, PlayingCardSuit.Diamonds),
                MakeCard(PlayingCardRank.Nine, PlayingCardSuit.Clubs),
                MakeCard(PlayingCardRank.King, PlayingCardSuit.Hearts),
            };

            PokerHandResult result = PokerHandResolver.Resolve(hand, config);

            Assert.AreEqual(PokerHandType.Pair, result.HandType);
            Assert.AreEqual(5, result.TotalDamage);
            Assert.AreEqual(0, result.RankBonusDamage);
        }

        [Test]
        public void PairOfJacks_GetsRankScaling()
        {
            GameConfigSO config = CreateConfig();
            List<CardDefinitionSO> hand = new()
            {
                MakeCard(PlayingCardRank.Jack, PlayingCardSuit.Hearts),
                MakeCard(PlayingCardRank.Jack, PlayingCardSuit.Spades),
                MakeCard(PlayingCardRank.Three, PlayingCardSuit.Diamonds),
                MakeCard(PlayingCardRank.Four, PlayingCardSuit.Clubs),
                MakeCard(PlayingCardRank.Ace, PlayingCardSuit.Hearts),
            };

            PokerHandResult result = PokerHandResolver.Resolve(hand, config);

            Assert.AreEqual(PokerHandType.Pair, result.HandType);
            Assert.AreEqual(11, result.TotalDamage);
            Assert.AreEqual(6, result.RankBonusDamage);
        }

        [Test]
        public void StraightFlush_UsesHighestStraightRankForScaling()
        {
            GameConfigSO config = CreateConfig();
            List<CardDefinitionSO> hand = new()
            {
                MakeCard(PlayingCardRank.Ten, PlayingCardSuit.Spades),
                MakeCard(PlayingCardRank.Jack, PlayingCardSuit.Spades),
                MakeCard(PlayingCardRank.Queen, PlayingCardSuit.Spades),
                MakeCard(PlayingCardRank.King, PlayingCardSuit.Spades),
                MakeCard(PlayingCardRank.Ace, PlayingCardSuit.Spades),
            };

            PokerHandResult result = PokerHandResolver.Resolve(hand, config);

            Assert.AreEqual(PokerHandType.StraightFlush, result.HandType);
            Assert.AreEqual(39, result.TotalDamage);
            Assert.AreEqual(9, result.RankBonusDamage);
        }

        [Test]
        public void SuitBonuses_WhenEnabled_AreApplied()
        {
            GameConfigSO config = CreateConfig();
            config.enableSuitFlavorBonuses = true;

            List<CardDefinitionSO> hand = new()
            {
                MakeCard(PlayingCardRank.Two, PlayingCardSuit.Hearts),
                MakeCard(PlayingCardRank.Five, PlayingCardSuit.Spades),
                MakeCard(PlayingCardRank.Seven, PlayingCardSuit.Diamonds),
                MakeCard(PlayingCardRank.Nine, PlayingCardSuit.Clubs),
                MakeCard(PlayingCardRank.King, PlayingCardSuit.Hearts),
            };

            PokerHandResult result = PokerHandResolver.Resolve(hand, config);

            Assert.AreEqual(2, result.HealBonus);
            Assert.AreEqual(1, result.ShieldBonus);
            Assert.AreEqual(1, result.EnergyBonus);
            Assert.AreEqual(10f, result.CritChanceBonusPercent);
        }

        private static GameConfigSO CreateConfig()
        {
            GameConfigSO config = ScriptableObject.CreateInstance<GameConfigSO>();
            config.rankScalingStart = 5;
            config.rankScalingPerRank = 1;
            config.highCardDamage = 2;
            config.pairDamage = 5;
            config.twoPairDamage = 8;
            config.threeOfAKindDamage = 10;
            config.straightDamage = 12;
            config.flushDamage = 15;
            config.fullHouseDamage = 20;
            config.fourOfAKindDamage = 25;
            config.straightFlushDamage = 30;
            config.heartsHealBonus = 2;
            config.spadesCritChanceBonus = 10f;
            config.diamondsEnergyBonus = 1;
            config.clubsShieldBonus = 1;
            return config;
        }

        private static CardDefinitionSO MakeCard(PlayingCardRank rank, PlayingCardSuit suit)
        {
            CardDefinitionSO card = ScriptableObject.CreateInstance<CardDefinitionSO>();
            card.ConfigureAsPlayingCard(suit, rank);
            return card;
        }
    }
}
