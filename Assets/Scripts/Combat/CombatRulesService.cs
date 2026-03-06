using System.Collections.Generic;
using System.Linq;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class CombatRulesService
    {
        public sealed class ActionResolution
        {
            public PokerHandResult pokerResult;
            public int finalDamage;
            public int heal;
            public int shield;
            public int cardsToDraw;
            public int createRandomNormalToDiscard;
            public int createRandomSkillToDiscard;
            public int enemyDamageDownFlat;
            public float enemyDamageDownPercent;
            public float bonusCritChance;
            public bool pairTriggered;
        }

        public bool IsValidOverlayForHand(CardDefinitionSO skillCard, PokerHandType handType)
        {
            if (skillCard == null || !skillCard.IsSkillCard)
            {
                return false;
            }

            return skillCard.OverlayRule switch
            {
                OverlayTargetRule.Any => true,
                OverlayTargetRule.PairOnly => handType == PokerHandType.Pair,
                OverlayTargetRule.TwoPairOnly => handType == PokerHandType.TwoPair,
                OverlayTargetRule.ThreeKindOnly => handType == PokerHandType.ThreeOfAKind,
                OverlayTargetRule.StraightOnly => handType == PokerHandType.Straight,
                OverlayTargetRule.FlushOnly => handType == PokerHandType.Flush,
                OverlayTargetRule.FullHouseOnly => handType == PokerHandType.FullHouse,
                OverlayTargetRule.FourKindOnly => handType == PokerHandType.FourOfAKind,
                OverlayTargetRule.StraightFlushOnly => handType == PokerHandType.StraightFlush,
                _ => false,
            };
        }

        public bool ValidatePlay(
            IReadOnlyList<CardDefinitionSO> selectedNormals,
            CardDefinitionSO selectedSkill,
            GameConfigSO config,
            out string reason)
        {
            reason = string.Empty;
            if (config == null)
            {
                reason = "Missing config.";
                return false;
            }

            if (selectedNormals == null)
            {
                reason = "No normal cards selected.";
                return false;
            }

            if (selectedNormals.Count != Mathf.Max(1, config.normalCardsPerPlay))
            {
                reason = $"Select exactly {Mathf.Max(1, config.normalCardsPerPlay)} normal cards.";
                return false;
            }

            if (selectedNormals.Any(card => card == null || !card.IsPlayingCard))
            {
                reason = "Only normal playing cards can fill the hand slot.";
                return false;
            }

            if (selectedSkill != null && !selectedSkill.IsSkillCard)
            {
                reason = "Overlay slot accepts only skill cards.";
                return false;
            }

            PokerHandResult poker = PokerHandResolver.Resolve(selectedNormals, config);
            if (selectedSkill != null && !IsValidOverlayForHand(selectedSkill, poker.HandType))
            {
                reason = $"{selectedSkill.DisplayName} cannot overlay {poker.HandType}.";
                return false;
            }

            return true;
        }

        public ActionResolution Resolve(
            IReadOnlyList<CardDefinitionSO> selectedNormals,
            CardDefinitionSO selectedSkill,
            GameConfigSO config)
        {
            PokerHandResult poker = PokerHandResolver.Resolve(selectedNormals, config);
            ActionResolution resolution = new()
            {
                pokerResult = poker,
                finalDamage = poker.TotalDamage,
                heal = poker.HealBonus,
                shield = poker.ShieldBonus,
                pairTriggered = poker.HandType == PokerHandType.Pair,
                bonusCritChance = poker.CritChanceBonusPercent,
            };

            if (selectedSkill == null || !selectedSkill.IsSkillCard)
            {
                return resolution;
            }

            IReadOnlyList<SkillCardEffectData> effects = selectedSkill.Effects;
            if (effects == null)
            {
                return resolution;
            }

            for (int i = 0; i < effects.Count; i++)
            {
                SkillCardEffectData effect = effects[i];
                if (effect == null)
                {
                    continue;
                }

                switch (effect.effectType)
                {
                    case SkillEffectType.AddFlatDamage:
                        resolution.finalDamage += Mathf.Max(0, effect.flatValue);
                        break;
                    case SkillEffectType.AddPercentDamage:
                        resolution.finalDamage = Mathf.RoundToInt(resolution.finalDamage * (1f + Mathf.Max(0f, effect.percentValue)));
                        break;
                    case SkillEffectType.GainShield:
                        resolution.shield += Mathf.Max(0, effect.flatValue);
                        break;
                    case SkillEffectType.Heal:
                        resolution.heal += Mathf.Max(0, effect.flatValue);
                        break;
                    case SkillEffectType.DrawCards:
                        resolution.cardsToDraw += Mathf.Max(0, effect.flatValue);
                        break;
                    case SkillEffectType.CreateRandomNormalCardToDiscard:
                        resolution.createRandomNormalToDiscard += Mathf.Max(0, effect.flatValue);
                        break;
                    case SkillEffectType.CreateRandomSkillCardToDiscard:
                        resolution.createRandomSkillToDiscard += Mathf.Max(0, effect.flatValue);
                        break;
                    case SkillEffectType.EnemyDamageDownFlat:
                        resolution.enemyDamageDownFlat += Mathf.Max(0, effect.flatValue);
                        break;
                    case SkillEffectType.EnemyDamageDownPercent:
                        resolution.enemyDamageDownPercent += Mathf.Max(0f, effect.percentValue);
                        break;
                    case SkillEffectType.GrantCritChance:
                        resolution.bonusCritChance += Mathf.Max(0f, effect.percentValue);
                        break;
                }
            }

            resolution.finalDamage = Mathf.Max(0, resolution.finalDamage + Mathf.Max(0, selectedSkill.Damage));
            return resolution;
        }
    }
}
