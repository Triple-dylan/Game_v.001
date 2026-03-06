using BlackLedger.Systems;
using NUnit.Framework;

namespace BlackLedger.Tests
{
    public sealed class SaveServiceTests
    {
        [Test]
        public void DeserializeAndUpgrade_FillsMissingCollections()
        {
            SaveService save = new("unit_test_save.json");
            string json = "{\"saveVersion\":0,\"alignment\":5}";

            var data = save.DeserializeAndUpgrade(json);

            Assert.NotNull(data);
            Assert.AreEqual(SaveService.CurrentVersion, data.saveVersion);
            Assert.NotNull(data.flags);
            Assert.NotNull(data.inventory);
            Assert.NotNull(data.npcStates);
            Assert.NotNull(data.characterSelection);
            Assert.AreEqual(5, data.alignment);
        }
    }
}
