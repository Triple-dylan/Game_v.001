using System.Collections.Generic;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class CombatDeckFactory
    {
        public const int StandardPlayingCardCount = 52;
        public const int SkillCardTargetCount = 14;

        public List<CardDefinitionSO> BuildCombatDeck(IReadOnlyList<CardDefinitionSO> skillPool)
        {
            List<CardDefinitionSO> deck = CreateStandardPlayingCards();
            IReadOnlyList<CardDefinitionSO> safePool = BuildSafeSkillPool(skillPool);

            for (int i = 0; i < SkillCardTargetCount; i++)
            {
                deck.Add(safePool[i % safePool.Count]);
            }

            return deck;
        }

        public CardDefinitionSO CreateRandomPlayingCard()
        {
            CardDefinitionSO created = ScriptableObject.CreateInstance<CardDefinitionSO>();
            PlayingCardSuit suit = (PlayingCardSuit)Random.Range(0, 4);
            PlayingCardRank rank = (PlayingCardRank)Random.Range((int)PlayingCardRank.Two, (int)PlayingCardRank.Ace + 1);
            created.ConfigureAsPlayingCard(suit, rank);
            return created;
        }

        public CardDefinitionSO ChooseRandomSkill(IReadOnlyList<CardDefinitionSO> skillPool)
        {
            IReadOnlyList<CardDefinitionSO> safePool = BuildSafeSkillPool(skillPool);
            int index = Random.Range(0, safePool.Count);
            return safePool[index];
        }

        private static List<CardDefinitionSO> CreateStandardPlayingCards()
        {
            List<CardDefinitionSO> cards = new(StandardPlayingCardCount);
            for (int suitIndex = 0; suitIndex < 4; suitIndex++)
            {
                for (int rankValue = 2; rankValue <= 14; rankValue++)
                {
                    CardDefinitionSO created = ScriptableObject.CreateInstance<CardDefinitionSO>();
                    created.ConfigureAsPlayingCard((PlayingCardSuit)suitIndex, (PlayingCardRank)rankValue);
                    cards.Add(created);
                }
            }

            return cards;
        }

        private static IReadOnlyList<CardDefinitionSO> BuildSafeSkillPool(IReadOnlyList<CardDefinitionSO> skillPool)
        {
            if (skillPool == null || skillPool.Count == 0)
            {
                return new[] { BuildFallbackSkillCard() };
            }

            List<CardDefinitionSO> filtered = new();
            for (int i = 0; i < skillPool.Count; i++)
            {
                CardDefinitionSO card = skillPool[i];
                if (card != null && card.IsSkillCard)
                {
                    filtered.Add(card);
                }
            }

            if (filtered.Count == 0)
            {
                filtered.Add(BuildFallbackSkillCard());
            }

            return filtered;
        }

        private static CardDefinitionSO BuildFallbackSkillCard()
        {
            CardDefinitionSO fallback = ScriptableObject.CreateInstance<CardDefinitionSO>();
            fallback.ConfigureAsSkillAdvanced(
                "skill.fallback.ember",
                "Fallback Ember",
                "Deal moderate damage.",
                4,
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
                        flatValue = 3,
                    },
                });
            return fallback;
        }
    }
}
