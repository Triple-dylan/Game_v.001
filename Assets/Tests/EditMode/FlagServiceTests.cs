using BlackLedger.Systems;
using NUnit.Framework;

namespace BlackLedger.Tests
{
    public sealed class FlagServiceTests
    {
        [Test]
        public void GrantFlag_DuplicateGrant_ReturnsFalseSecondTime()
        {
            FlagService flags = new();

            bool first = flags.GrantFlag("hub.portal.open");
            bool second = flags.GrantFlag("hub.portal.open");

            Assert.IsTrue(first);
            Assert.IsFalse(second);
            Assert.IsTrue(flags.HasFlag("hub.portal.open"));
        }
    }
}
