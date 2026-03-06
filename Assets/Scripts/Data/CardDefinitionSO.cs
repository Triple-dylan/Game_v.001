using System.Collections.Generic;
using UnityEngine;

namespace BlackLedger.Data
{
    [CreateAssetMenu(menuName = "Black Ledger/Cards/Card Definition", fileName = "Card_")]
    public sealed class CardDefinitionSO : ScriptableObject
    {
        [SerializeField] private CombatCardKind cardKind = CombatCardKind.Skill;
        [SerializeField] private string cardId = "card.id";
        [SerializeField] private string displayName = "Unnamed Card";
        [TextArea]
        [SerializeField] private string description = "Card effect description.";
        [Min(0)]
        [SerializeField] private int damage = 4;
        [SerializeField] private bool isRareRecallItem;
        [SerializeField] private PlayingCardSuit suit = PlayingCardSuit.Hearts;
        [SerializeField] private PlayingCardRank rank = PlayingCardRank.Two;
        [SerializeField] private SinTag sinTag = SinTag.None;
        [SerializeField] private SkillRoleTag roleTag = SkillRoleTag.Offense;
        [SerializeField] private SkillRarity skillRarity = SkillRarity.Common;
        [SerializeField] private OverlayTargetRule overlayTargetRule = OverlayTargetRule.Any;
        [SerializeField] private bool retainAfterPlay;
        [SerializeField] private bool exhaustAfterPlay;
        [SerializeField] private List<SkillCardEffectData> effectList = new();

        public CombatCardKind CardKind => cardKind;
        public string CardId => cardId;
        public string DisplayName => displayName;
        public string Description => description;
        public int Damage => damage;
        public bool IsRareRecallItem => isRareRecallItem;
        public bool IsSkillCard => cardKind == CombatCardKind.Skill;
        public bool IsPlayingCard => cardKind == CombatCardKind.PlayingCard;
        public PlayingCardSuit Suit => suit;
        public PlayingCardRank Rank => rank;
        public SinTag Sin => sinTag;
        public SkillRoleTag Role => roleTag;
        public SkillRarity Rarity => skillRarity;
        public OverlayTargetRule OverlayRule => overlayTargetRule;
        public bool RetainAfterPlay => retainAfterPlay;
        public bool ExhaustAfterPlay => exhaustAfterPlay;
        public IReadOnlyList<SkillCardEffectData> Effects => effectList;

        public void ConfigureAsSkill(string id, string name, string text, int baseDamage, bool rareRecall)
        {
            cardKind = CombatCardKind.Skill;
            cardId = string.IsNullOrWhiteSpace(id) ? "skill.card" : id;
            displayName = string.IsNullOrWhiteSpace(name) ? "Unnamed Skill" : name;
            description = text ?? string.Empty;
            damage = Mathf.Max(0, baseDamage);
            isRareRecallItem = rareRecall;
            sinTag = SinTag.None;
            roleTag = SkillRoleTag.Offense;
            skillRarity = SkillRarity.Common;
            overlayTargetRule = OverlayTargetRule.Any;
            retainAfterPlay = false;
            exhaustAfterPlay = false;
            effectList ??= new List<SkillCardEffectData>();
            effectList.Clear();
        }

        public void ConfigureAsSkillAdvanced(
            string id,
            string name,
            string text,
            int baseDamage,
            SinTag sin,
            SkillRoleTag role,
            SkillRarity rarity,
            OverlayTargetRule targetRule,
            bool retain,
            bool exhaust,
            IEnumerable<SkillCardEffectData> effects)
        {
            ConfigureAsSkill(id, name, text, baseDamage, false);
            sinTag = sin;
            roleTag = role;
            skillRarity = rarity;
            overlayTargetRule = targetRule;
            retainAfterPlay = retain;
            exhaustAfterPlay = exhaust;
            effectList.Clear();
            if (effects == null)
            {
                return;
            }

            foreach (SkillCardEffectData effect in effects)
            {
                if (effect == null)
                {
                    continue;
                }

                effectList.Add(new SkillCardEffectData
                {
                    effectType = effect.effectType,
                    flatValue = effect.flatValue,
                    percentValue = effect.percentValue,
                    durationTurns = effect.durationTurns,
                });
            }
        }

        public void ConfigureAsPlayingCard(PlayingCardSuit playingCardSuit, PlayingCardRank playingCardRank)
        {
            cardKind = CombatCardKind.PlayingCard;
            suit = playingCardSuit;
            rank = playingCardRank;
            cardId = $"playing.{GetRankCode(rank)}.{GetSuitCode(suit)}";
            displayName = $"{GetRankCode(rank)}{GetSuitCode(suit)}";
            description = $"Playing card: {rank} of {suit}";
            damage = 0;
            isRareRecallItem = false;
            sinTag = SinTag.None;
            roleTag = SkillRoleTag.Offense;
            skillRarity = SkillRarity.Common;
            overlayTargetRule = OverlayTargetRule.Any;
            retainAfterPlay = false;
            exhaustAfterPlay = false;
            effectList ??= new List<SkillCardEffectData>();
            effectList.Clear();
        }

        private static string GetSuitCode(PlayingCardSuit value)
        {
            return value switch
            {
                PlayingCardSuit.Hearts => "H",
                PlayingCardSuit.Spades => "S",
                PlayingCardSuit.Diamonds => "D",
                PlayingCardSuit.Clubs => "C",
                _ => "X",
            };
        }

        private static string GetRankCode(PlayingCardRank value)
        {
            return value switch
            {
                PlayingCardRank.Two => "2",
                PlayingCardRank.Three => "3",
                PlayingCardRank.Four => "4",
                PlayingCardRank.Five => "5",
                PlayingCardRank.Six => "6",
                PlayingCardRank.Seven => "7",
                PlayingCardRank.Eight => "8",
                PlayingCardRank.Nine => "9",
                PlayingCardRank.Ten => "10",
                PlayingCardRank.Jack => "J",
                PlayingCardRank.Queen => "Q",
                PlayingCardRank.King => "K",
                PlayingCardRank.Ace => "A",
                _ => "?",
            };
        }
    }
}
