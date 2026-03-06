using System.Collections.Generic;
using BlackLedger.Data;

namespace BlackLedger.Systems
{
    public sealed class DeathResolutionService
    {
        public List<InventoryItemSaveData> ResolveOnDeath(IReadOnlyList<InventoryItemSaveData> currentInventory)
        {
            List<InventoryItemSaveData> result = new();
            if (currentInventory == null)
            {
                return result;
            }

            for (int i = 0; i < currentInventory.Count; i++)
            {
                InventoryItemSaveData item = currentInventory[i];
                if (item == null || item.category == ItemCategory.Contraband)
                {
                    continue;
                }

                result.Add(new InventoryItemSaveData
                {
                    itemId = item.itemId,
                    category = item.category,
                    quantity = item.quantity,
                });
            }

            return result;
        }

        public void ApplyToInventory(InventoryService inventoryService)
        {
            List<InventoryItemSaveData> filtered = ResolveOnDeath(inventoryService.Items);
            inventoryService.Import(filtered);
        }
    }
}
