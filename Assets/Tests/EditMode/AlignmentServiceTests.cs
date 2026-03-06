using BlackLedger.Data;
using BlackLedger.Systems;
using NUnit.Framework;

namespace BlackLedger.Tests
{
    public sealed class AlignmentServiceTests
    {
        [Test]
        public void SetAlignment_ClampsAcrossThresholds_AndUpdatesTier()
        {
            AlignmentService service = new(-100, 100, 40, -40);

            service.SetAlignment(-100);
            Assert.AreEqual(-100, service.Alignment);
            Assert.AreEqual(AlignmentTier.Profane, service.CurrentTier);

            service.SetAlignment(-40);
            Assert.AreEqual(AlignmentTier.Profane, service.CurrentTier);

            service.SetAlignment(39);
            Assert.AreEqual(AlignmentTier.Neutral, service.CurrentTier);

            service.SetAlignment(40);
            Assert.AreEqual(AlignmentTier.Radiant, service.CurrentTier);

            service.SetAlignment(999);
            Assert.AreEqual(100, service.Alignment);
            Assert.AreEqual(AlignmentTier.Radiant, service.CurrentTier);
        }
    }
}
