using UnityEngine;

namespace BlackLedger.Data
{
    public enum ItemCategory
    {
        PermanentUnlock = 0,
        Soulbound = 1,
        Contraband = 2,
        CarryInGear = 3,
        QuestToken = 4,
    }

    [CreateAssetMenu(menuName = "Black Ledger/Items/Item Definition", fileName = "Item_")]
    public sealed class ItemDefinitionSO : ScriptableObject
    {
        [SerializeField] private string itemId = "item.id";
        [SerializeField] private string displayName = "Unnamed Item";
        [SerializeField] private ItemCategory category = ItemCategory.CarryInGear;

        public string ItemId => itemId;
        public string DisplayName => displayName;
        public ItemCategory Category => category;
    }
}
