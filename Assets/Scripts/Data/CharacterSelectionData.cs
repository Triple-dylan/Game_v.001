using System;

namespace BlackLedger.Data
{
    public enum BodyType
    {
        A = 0,
        B = 1,
    }

    [Serializable]
    public sealed class CharacterSelectionData
    {
        public BodyType bodyType = BodyType.A;
        public int hairIndex;
        public int skinToneIndex;

        public CharacterSelectionData Clone()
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
