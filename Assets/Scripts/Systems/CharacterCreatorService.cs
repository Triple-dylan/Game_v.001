using System;
using BlackLedger.Data;

namespace BlackLedger.Systems
{
    public sealed class CharacterCreatorService
    {
        private CharacterSelectionData selection = new();

        public event Action SelectionChanged;

        public CharacterSelectionData Selection => selection.Clone();

        public void Import(CharacterSelectionData imported)
        {
            selection = imported?.Clone() ?? new CharacterSelectionData();
            SelectionChanged?.Invoke();
        }

        public void SetBodyType(BodyType bodyType)
        {
            if (selection.bodyType == bodyType)
            {
                return;
            }

            selection.bodyType = bodyType;
            SelectionChanged?.Invoke();
        }

        public void SetHairIndex(int index)
        {
            if (selection.hairIndex == index)
            {
                return;
            }

            selection.hairIndex = index;
            SelectionChanged?.Invoke();
        }

        public void SetSkinToneIndex(int index)
        {
            if (selection.skinToneIndex == index)
            {
                return;
            }

            selection.skinToneIndex = index;
            SelectionChanged?.Invoke();
        }

        public void SetSelection(CharacterSelectionData updatedSelection)
        {
            if (updatedSelection == null)
            {
                return;
            }

            bool changed =
                selection.bodyType != updatedSelection.bodyType ||
                selection.hairIndex != updatedSelection.hairIndex ||
                selection.skinToneIndex != updatedSelection.skinToneIndex;

            if (!changed)
            {
                return;
            }

            selection = updatedSelection.Clone();
            SelectionChanged?.Invoke();
        }
    }
}
