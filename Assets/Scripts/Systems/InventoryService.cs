using System;
using System.Collections.Generic;
using BlackLedger.Data;

namespace BlackLedger.Systems
{
    public sealed class InventoryService
    {
        private readonly List<InventoryItemSaveData> items = new();

        public event Action InventoryChanged;

        public IReadOnlyList<InventoryItemSaveData> Items => items;

        public void Import(List<InventoryItemSaveData> imported)
        {
            items.Clear();
            if (imported != null)
            {
                foreach (InventoryItemSaveData item in imported)
                {
                    if (item == null || string.IsNullOrWhiteSpace(item.itemId) || item.quantity <= 0)
                    {
                        continue;
                    }

                    items.Add(new InventoryItemSaveData
                    {
                        itemId = item.itemId,
                        category = item.category,
                        quantity = item.quantity,
                    });
                }
            }

            InventoryChanged?.Invoke();
        }

        public List<InventoryItemSaveData> Export()
        {
            List<InventoryItemSaveData> snapshot = new(items.Count);
            foreach (InventoryItemSaveData item in items)
            {
                snapshot.Add(new InventoryItemSaveData
                {
                    itemId = item.itemId,
                    category = item.category,
                    quantity = item.quantity,
                });
            }

            return snapshot;
        }

        public void AddItem(string itemId, ItemCategory category, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                InventoryItemSaveData item = items[i];
                if (!string.Equals(item.itemId, itemId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                item.quantity += quantity;
                InventoryChanged?.Invoke();
                return;
            }

            items.Add(new InventoryItemSaveData
            {
                itemId = itemId,
                category = category,
                quantity = quantity,
            });
            InventoryChanged?.Invoke();
        }

        public void RemoveCategory(ItemCategory category)
        {
            int removed = items.RemoveAll(x => x.category == category);
            if (removed > 0)
            {
                InventoryChanged?.Invoke();
            }
        }
    }
}
