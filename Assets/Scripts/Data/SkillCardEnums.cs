namespace BlackLedger.Data
{
    public enum SkillRoleTag
    {
        Offense = 0,
        Control = 1,
        Sustain = 2,
        Economy = 3,
    }

    public enum SkillRarity
    {
        Common = 0,
        Rare = 1,
        Epic = 2,
        Legendary = 3,
    }

    public enum OverlayTargetRule
    {
        Any = 0,
        PairOnly = 1,
        TwoPairOnly = 2,
        ThreeKindOnly = 3,
        StraightOnly = 4,
        FlushOnly = 5,
        FullHouseOnly = 6,
        FourKindOnly = 7,
        StraightFlushOnly = 8,
    }

    public enum SkillEffectType
    {
        AddFlatDamage = 0,
        AddPercentDamage = 1,
        GainShield = 2,
        Heal = 3,
        DrawCards = 4,
        CreateRandomNormalCardToDiscard = 5,
        CreateRandomSkillCardToDiscard = 6,
        EnemyDamageDownFlat = 7,
        EnemyDamageDownPercent = 8,
        GrantCritChance = 9,
    }
}
