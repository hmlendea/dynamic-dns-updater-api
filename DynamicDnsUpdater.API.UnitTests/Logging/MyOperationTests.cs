using System;

using NUnit.Framework;

using DynamicDnsUpdater.API.Logging;
using NuciLog.Core;

namespace DynamicDnsUpdater.API.UnitTests.Logging
{
    [TestFixture]
    public class MyOperationTests
    {
        // ── Static Properties ──────────────────────────────────────────

        [Test]
        public void GivenUpdateDnsRecord_WhenAccessed_ThenReturnsOperationWithCorrectName()
        {
            var op = MyOperation.UpdateDnsRecord;
            Assert.That(op, Is.InstanceOf<Operation>());
            Assert.That(op.Name, Is.EqualTo("UpdateDnsRecord"));
        }

        // ── Immutability ───────────────────────────────────────────────

        [Test]
        public void GivenUpdateDnsRecord_WhenAccessedMultipleTimes_ThenReturnsNewInstances()
        {
            var op1 = MyOperation.UpdateDnsRecord;
            var op2 = MyOperation.UpdateDnsRecord;

            // Each access creates a new instance
            Assert.That(op1, Is.Not.SameAs(op2));
            // But they have the same name
            Assert.That(op1.Name, Is.EqualTo(op2.Name));
        }
    }
}