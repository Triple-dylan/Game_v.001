using System;
using System.Collections.Generic;

namespace BlackLedger.Data
{
    [Serializable]
    public sealed class InventoryItemSaveData
    {
        public string itemId;
        public ItemCategory category;
        public int quantity;
    }

    [Serializable]
    public sealed class NpcStateSaveData
    {
        public string npcId;
        public bool interacted;
    }

    [Serializable]
    public sealed class SaveDataV1
    {
        public int saveVersion = 1;
        public int alignment;
        public List<string> flags = new();
        public List<NpcStateSaveData> npcStates = new();
        public List<InventoryItemSaveData> inventory = new();
        public CharacterSelectionData characterSelection = new();
        public RunStateSaveData runState = new();
    }
}
