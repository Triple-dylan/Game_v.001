using System;

namespace BlackLedger.Data
{
    [Serializable]
    public sealed class SkillCardEffectData
    {
        public SkillEffectType effectType;
        public int flatValue;
        public float percentValue;
        public int durationTurns;
    }
}
