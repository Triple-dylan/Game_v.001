using BlackLedger.Data;

namespace BlackLedger.Combat
{
    public readonly struct PokerHandResult
    {
        public PokerHandResult(
            PokerHandType handType,
            int primaryRank,
            int baseDamage,
            int rankBonusDamage,
            int totalDamage,
            int healBonus,
            int shieldBonus,
            int energyBonus,
            float critChanceBonusPercent)
        {
            HandType = handType;
            PrimaryRank = primaryRank;
            BaseDamage = baseDamage;
            RankBonusDamage = rankBonusDamage;
            TotalDamage = totalDamage;
            HealBonus = healBonus;
            ShieldBonus = shieldBonus;
            EnergyBonus = energyBonus;
            CritChanceBonusPercent = critChanceBonusPercent;
        }

        public PokerHandType HandType { get; }
        public int PrimaryRank { get; }
        public int BaseDamage { get; }
        public int RankBonusDamage { get; }
        public int TotalDamage { get; }
        public int HealBonus { get; }
        public int ShieldBonus { get; }
        public int EnergyBonus { get; }
        public float CritChanceBonusPercent { get; }
    }
}
