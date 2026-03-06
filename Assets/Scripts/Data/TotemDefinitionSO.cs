using UnityEngine;

namespace BlackLedger.Data
{
    public enum TotemTone
    {
        Holy = 0,
        Demonic = 1,
    }

    public enum TotemEffectType
    {
        AddRandomNormalToDiscardEndPlayerTurn = 0,
        PairCreatesRandomSkillToDiscard = 1,
        ExtraAceBonusDraw = 2,
    }

    [CreateAssetMenu(menuName = "Black Ledger/Totems/Totem Definition", fileName = "Totem_")]
    public sealed class TotemDefinitionSO : ScriptableObject
    {
        [SerializeField] private string totemId = "totem.id";
        [SerializeField] private string displayName = "Unnamed Totem";
        [TextArea]
        [SerializeField] private string description = "Totem effect description.";
        [SerializeField] private TotemTone tone;
        [SerializeField] private TotemEffectType effectType;
        [SerializeField] private int flatValue = 1;

        public string TotemId => totemId;
        public string DisplayName => displayName;
        public string Description => description;
        public TotemTone Tone => tone;
        public TotemEffectType EffectType => effectType;
        public int FlatValue => flatValue;
    }
}
