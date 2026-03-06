using UnityEngine;

namespace BlackLedger.Data
{
    [CreateAssetMenu(menuName = "Black Ledger/Character/Character Preset", fileName = "CharacterPreset_")]
    public sealed class CharacterPresetSO : ScriptableObject
    {
        [SerializeField] private string presetId = "preset.default";
        [SerializeField] private string displayName = "Unnamed Preset";
        [TextArea]
        [SerializeField] private string description = "Preset flavor text.";
        [SerializeField] private BodyType bodyType = BodyType.A;
        [SerializeField] private int hairIndex;
        [SerializeField] private int skinToneIndex;

        public string PresetId => presetId;
        public string DisplayName => displayName;
        public string Description => description;

        public CharacterSelectionData ToSelection()
        {
            return new CharacterSelectionData
            {
                bodyType = bodyType,
                hairIndex = hairIndex,
                skinToneIndex = skinToneIndex,
            };
        }
    }
}
