using System;

using NUnit.Framework;

using DynamicDnsUpdater.API.Logging;
using NuciLog.Core;

namespace DynamicDnsUpdater.API.UnitTests.Logging
{
    [TestFixture]
    public class MyLogInfoKeyTests
    {
        // ── Static Properties ──────────────────────────────────────────

        [Test]
        public void GivenProviderKey_WhenAccessed_ThenReturnsLogInfoKeyWithCorrectName()
        {
            var key = MyLogInfoKey.Provider;
            Assert.That(key, Is.InstanceOf<LogInfoKey>());
            Assert.That(key.Name, Is.EqualTo("Provider"));
        }

        [Test]
        public void GivenDomainNameKey_WhenAccessed_ThenReturnsLogInfoKeyWithCorrectName()
        {
            var key = MyLogInfoKey.DomainName;
            Assert.That(key, Is.InstanceOf<LogInfoKey>());
            Assert.That(key.Name, Is.EqualTo("DomainName"));
        }

        [Test]
        public void GivenIpAddressKey_WhenAccessed_ThenReturnsLogInfoKeyWithCorrectName()
        {
            var key = MyLogInfoKey.IpAddress;
            Assert.That(key, Is.InstanceOf<LogInfoKey>());
            Assert.That(key.Name, Is.EqualTo("IpAddress"));
        }

        // ── Immutability ───────────────────────────────────────────────

        [Test]
        public void GivenProviderKey_WhenAccessedMultipleTimes_ThenReturnsNewInstances()
        {
            var key1 = MyLogInfoKey.Provider;
            var key2 = MyLogInfoKey.Provider;

            // Each access creates a new instance
            Assert.That(key1, Is.Not.SameAs(key2));
            // But they have the same name
            Assert.That(key1.Name, Is.EqualTo(key2.Name));
        }

        [Test]
        public void GivenDomainNameKey_WhenAccessedMultipleTimes_ThenReturnsNewInstances()
        {
            var key1 = MyLogInfoKey.DomainName;
            var key2 = MyLogInfoKey.DomainName;

            Assert.That(key1, Is.Not.SameAs(key2));
            Assert.That(key1.Name, Is.EqualTo(key2.Name));
        }

        [Test]
        public void GivenIpAddressKey_WhenAccessedMultipleTimes_ThenReturnsNewInstances()
        {
            var key1 = MyLogInfoKey.IpAddress;
            var key2 = MyLogInfoKey.IpAddress;

            Assert.That(key1, Is.Not.SameAs(key2));
            Assert.That(key1.Name, Is.EqualTo(key2.Name));
        }

        // ── Distinct Keys ──────────────────────────────────────────────

        [Test]
        public void GivenDifferentKeys_WhenCompared_ThenAreNotEqual()
        {
            Assert.That(MyLogInfoKey.Provider, Is.Not.EqualTo(MyLogInfoKey.DomainName));
            Assert.That(MyLogInfoKey.Provider, Is.Not.EqualTo(MyLogInfoKey.IpAddress));
            Assert.That(MyLogInfoKey.DomainName, Is.Not.EqualTo(MyLogInfoKey.IpAddress));
        }
    }
}