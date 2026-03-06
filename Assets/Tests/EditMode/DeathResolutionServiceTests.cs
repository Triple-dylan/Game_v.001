using System.Collections.Generic;
using BlackLedger.Data;
using BlackLedger.Systems;
using NUnit.Framework;

namespace BlackLedger.Tests
{
    public sealed class DeathResolutionServiceTests
    {
        [Test]
        public void ResolveOnDeath_RemovesOnlyContraband()
        {
            DeathResolutionService service = new();
            List<InventoryItemSaveData> input = new()
            {
                new InventoryItemSaveData { itemId = "a", category = ItemCategory.CarryInGear, quantity = 1 },
                new InventoryItemSaveData { itemId = "b", category = ItemCategory.Contraband, quantity = 2 },
                new InventoryItemSaveData { itemId = "c", category = ItemCategory.Soulbound, quantity = 1 },
            };

            List<InventoryItemSaveData> output = service.ResolveOnDeath(input);

            Assert.AreEqual(2, output.Count);
            Assert.IsFalse(output.Exists(x => x.category == ItemCategory.Contraband));
            Assert.IsTrue(output.Exists(x => x.itemId == "a"));
            Assert.IsTrue(output.Exists(x => x.itemId == "c"));
        }
    }
}
