using System.Collections.Generic;
using System.Linq;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public static class PokerHandResolver
    {
        public static PokerHandResult Resolve(IReadOnlyList<CardDefinitionSO> cards, GameConfigSO config)
        {
            if (cards == null || config == null)
            {
                return new PokerHandResult(PokerHandType.HighCard, 0, 0, 0, 0, 0, 0, 0, 0f);
            }

            List<CardDefinitionSO> playingCards = cards.Where(c => c != null && c.IsPlayingCard).Take(5).ToList();
            if (playingCards.Count == 0)
            {
                return new PokerHandResult(PokerHandType.HighCard, 0, 0, 0, 0, 0, 0, 0, 0f);
            }

            List<int> ranks = playingCards.Select(c => (int)c.Rank).OrderByDescending(v => v).ToList();
            Dictionary<int, int> rankCounts = BuildRankCounts(ranks);

            bool flush = IsFlush(playingCards);
            bool straight = TryGetStraightHighRank(ranks, out int straightHighRank);

            PokerHandType handType = ResolveHandType(rankCounts, straight, flush);
            int primaryRank = ResolvePrimaryRank(handType, rankCounts, ranks, straightHighRank);
            int baseDamage = Mathf.Max(0, config.GetBaseDamage(handType));
            int rankBonus = Mathf.Max(0, (primaryRank - config.rankScalingStart) * config.rankScalingPerRank);
            int totalDamage = baseDamage + rankBonus;

            int heal = 0;
            int shield = 0;
            int energy = 0;
            float crit = 0f;

            if (config.enableSuitFlavorBonuses)
            {
                bool hasHearts = playingCards.Any(c => c.Suit == PlayingCardSuit.Hearts);
                bool hasSpades = playingCards.Any(c => c.Suit == PlayingCardSuit.Spades);
                bool hasDiamonds = playingCards.Any(c => c.Suit == PlayingCardSuit.Diamonds);
                bool hasClubs = playingCards.Any(c => c.Suit == PlayingCardSuit.Clubs);

                heal = hasHearts ? Mathf.Max(0, config.heartsHealBonus) : 0;
                crit = hasSpades ? Mathf.Max(0f, config.spadesCritChanceBonus) : 0f;
                energy = hasDiamonds ? Mathf.Max(0, config.diamondsEnergyBonus) : 0;
                shield = hasClubs ? Mathf.Max(0, config.clubsShieldBonus) : 0;
            }

            return new PokerHandResult(
                handType,
                primaryRank,
                baseDamage,
                rankBonus,
                totalDamage,
                heal,
                shield,
                energy,
                crit);
        }

        private static Dictionary<int, int> BuildRankCounts(IReadOnlyList<int> ranks)
        {
            Dictionary<int, int> map = new();
            for (int i = 0; i < ranks.Count; i++)
            {
                int rank = ranks[i];
                if (!map.ContainsKey(rank))
                {
                    map[rank] = 0;
                }

                map[rank] += 1;
            }

            return map;
        }

        private static bool IsFlush(IReadOnlyList<CardDefinitionSO> cards)
        {
            if (cards.Count == 0)
            {
                return false;
            }

            PlayingCardSuit firstSuit = cards[0].Suit;
            for (int i = 1; i < cards.Count; i++)
            {
                if (cards[i].Suit != firstSuit)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TryGetStraightHighRank(IReadOnlyList<int> ranksDescending, out int highRank)
        {
            highRank = 0;
            List<int> distinct = ranksDescending.Distinct().OrderBy(v => v).ToList();
            if (distinct.Count != 5)
            {
                return false;
            }

            bool regularStraight = distinct[4] - distinct[0] == 4;
            if (regularStraight)
            {
                highRank = distinct[4];
                return true;
            }

            // Wheel straight: A,2,3,4,5
            if (distinct.SequenceEqual(new[] { 2, 3, 4, 5, 14 }))
            {
                highRank = 5;
                return true;
            }

            return false;
        }

        private static PokerHandType ResolveHandType(
            IReadOnlyDictionary<int, int> rankCounts,
            bool straight,
            bool flush)
        {
            if (straight && flush)
            {
                return PokerHandType.StraightFlush;
            }

            if (rankCounts.Any(kv => kv.Value == 4))
            {
                return PokerHandType.FourOfAKind;
            }

            bool hasThree = rankCounts.Any(kv => kv.Value == 3);
            bool hasPair = rankCounts.Any(kv => kv.Value == 2);
            if (hasThree && hasPair)
            {
                return PokerHandType.FullHouse;
            }

            if (flush)
            {
                return PokerHandType.Flush;
            }

            if (straight)
            {
                return PokerHandType.Straight;
            }

            if (hasThree)
            {
                return PokerHandType.ThreeOfAKind;
            }

            int pairCount = rankCounts.Count(kv => kv.Value == 2);
            if (pairCount >= 2)
            {
                return PokerHandType.TwoPair;
            }

            if (pairCount == 1)
            {
                return PokerHandType.Pair;
            }

            return PokerHandType.HighCard;
        }

        private static int ResolvePrimaryRank(
            PokerHandType handType,
            IReadOnlyDictionary<int, int> rankCounts,
            IReadOnlyList<int> ranksDescending,
            int straightHighRank)
        {
            return handType switch
            {
                PokerHandType.Pair => HighestRankWithCount(rankCounts, 2),
                PokerHandType.TwoPair => HighestRankWithCount(rankCounts, 2),
                PokerHandType.ThreeOfAKind => HighestRankWithCount(rankCounts, 3),
                PokerHandType.Straight => straightHighRank,
                PokerHandType.Flush => ranksDescending[0],
                PokerHandType.FullHouse => HighestRankWithCount(rankCounts, 3),
                PokerHandType.FourOfAKind => HighestRankWithCount(rankCounts, 4),
                PokerHandType.StraightFlush => straightHighRank,
                _ => ranksDescending[0],
            };
        }

        private static int HighestRankWithCount(IReadOnlyDictionary<int, int> rankCounts, int count)
        {
            int highest = 0;
            foreach (KeyValuePair<int, int> pair in rankCounts)
            {
                if (pair.Value == count && pair.Key > highest)
                {
                    highest = pair.Key;
                }
            }

            return highest;
        }
    }
}
