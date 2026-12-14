using System;
using System.Text.Json;

using NUnit.Framework;

using DynamicDnsUpdater.API.Requests;

namespace DynamicDnsUpdater.API.UnitTests.Requests
{
    [TestFixture]
    public class PutDnsRecordRequestTests
    {
        // ── JsonPropertyName ───────────────────────────────────────────

        [Test]
        public void GivenIpAddress_WhenSerializing_ThenUsesIpPropertyName()
        {
            var request = new PutDnsRecordRequest { IpAddress = "192.0.2.1" };
            string json = JsonSerializer.Serialize(request);

            Assert.That(json, Does.Contain("\"ip\":\"192.0.2.1\""));
        }

        [Test]
        public void GivenDnsProvider_WhenSerializing_ThenUsesProviderPropertyName()
        {
            var request = new PutDnsRecordRequest { DnsProvider = "Gandi" };
            string json = JsonSerializer.Serialize(request);

            Assert.That(json, Does.Contain("\"provider\":\"Gandi\""));
        }

        [Test]
        public void GivenIpAddress_WhenDeserializing_ThenReadsFromIpProperty()
        {
            string json = "{\"ip\":\"192.0.2.1\"}";
            var request = JsonSerializer.Deserialize<PutDnsRecordRequest>(json);

            Assert.That(request.IpAddress, Is.EqualTo("192.0.2.1"));
        }

        [Test]
        public void GivenDnsProvider_WhenDeserializing_ThenReadsFromProviderProperty()
        {
            string json = "{\"provider\":\"Gandi\"}";
            var request = JsonSerializer.Deserialize<PutDnsRecordRequest>(json);

            Assert.That(request.DnsProvider, Is.EqualTo("Gandi"));
        }

        [Test]
        public void GivenBothProperties_WhenSerializingAndDeserializing_ThenRoundTrips()
        {
            var original = new PutDnsRecordRequest
            {
                IpAddress = "192.0.2.1",
                DnsProvider = "Gandi"
            };

            string json = JsonSerializer.Serialize(original);
            var deserialized = JsonSerializer.Deserialize<PutDnsRecordRequest>(json);

            Assert.That(deserialized.IpAddress, Is.EqualTo(original.IpAddress));
            Assert.That(deserialized.DnsProvider, Is.EqualTo(original.DnsProvider));
        }

        // ── Default Values ─────────────────────────────────────────────

        [Test]
        public void GivenNewRequest_WhenCreated_ThenIpAddressIsNull()
        {
            var request = new PutDnsRecordRequest();

            Assert.That(request.IpAddress, Is.Null);
        }

        [Test]
        public void GivenNewRequest_WhenCreated_ThenDnsProviderIsNull()
        {
            var request = new PutDnsRecordRequest();

            Assert.That(request.DnsProvider, Is.Null);
        }

        // ── Inheritance ────────────────────────────────────────────────

        [Test]
        public void GivenRequest_WhenCreated_ThenInheritsFromNuciApiRequest()
        {
            var request = new PutDnsRecordRequest();

            Assert.That(request, Is.InstanceOf<NuciAPI.Requests.NuciApiRequest>());
        }

        // ── Property Assignment ────────────────────────────────────────

        [Test]
        public void GivenIpAddress_WhenSetting_ThenGetsSameValue()
        {
            var request = new PutDnsRecordRequest();
            request.IpAddress = "192.0.2.1";

            Assert.That(request.IpAddress, Is.EqualTo("192.0.2.1"));
        }

        [Test]
        public void GivenDnsProvider_WhenSetting_ThenGetsSameValue()
        {
            var request = new PutDnsRecordRequest();
            request.DnsProvider = "Gandi";

            Assert.That(request.DnsProvider, Is.EqualTo("Gandi"));
        }

        [Test]
        public void GivenIpv6Address_WhenSetting_ThenGetsSameValue()
        {
            var request = new PutDnsRecordRequest();
            request.IpAddress = "2001:db8::1";

            Assert.That(request.IpAddress, Is.EqualTo("2001:db8::1"));
        }

        [Test]
        public void GivenEmptyString_WhenSettingIpAddress_ThenGetsEmptyString()
        {
            var request = new PutDnsRecordRequest();
            request.IpAddress = "";

            Assert.That(request.IpAddress, Is.EqualTo(""));
        }

        [Test]
        public void GivenWhitespace_WhenSettingIpAddress_ThenGetsWhitespace()
        {
            var request = new PutDnsRecordRequest();
            request.IpAddress = "   ";

            Assert.That(request.IpAddress, Is.EqualTo("   "));
        }
    }
}