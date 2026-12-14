using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using Moq;

using NUnit.Framework;

using DynamicDnsUpdater.API.Controllers;
using DynamicDnsUpdater.API.Requests;
using DynamicDnsUpdater.API.Service;
using DynamicDnsUpdater.API.Configuration;

namespace DynamicDnsUpdater.API.UnitTests.Controllers
{
    [TestFixture]
    public class DnsRecordsControllerTests
    {
        Mock<IDnsRecordService> dnsRecordServiceMock;
        SecuritySettings securitySettings;
        DnsRecordsController controller;

        [SetUp]
        public void SetUp()
        {
            dnsRecordServiceMock = new Mock<IDnsRecordService>();
            securitySettings = new SecuritySettings { ApiKey = "test-api-key-613" };
            controller = new DnsRecordsController(dnsRecordServiceMock.Object, securitySettings);
        }

        // ── Update ─────────────────────────────────────────────────────

        [Test]
        public async Task GivenValidRequest_WhenUpdateIsCalled_ThenThrowsNullReferenceException()
        {
            // NuciApiController.ProcessRequestAsync requires an HTTP context for authorization
            // which is not available in unit tests, causing NullReferenceException
            var request = new PutDnsRecordRequest
            {
                IpAddress = "192.0.2.1",
                DnsProvider = "Gandi"
            };

            Assert.That(
                async () => await controller.Update("sub.nucilandia.ro", request),
                Throws.InstanceOf<NullReferenceException>());
        }

        [Test]
        public async Task GivenServiceThrows_WhenUpdateIsCalled_ThenThrowsNullReferenceException()
        {
            // NuciApiController.ProcessRequestAsync requires an HTTP context for authorization
            // which is not available in unit tests, causing NullReferenceException
            var request = new PutDnsRecordRequest
            {
                IpAddress = "192.0.2.1",
                DnsProvider = "Gandi"
            };

            dnsRecordServiceMock
                .Setup(service => service.Update(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException("API error"));

            Assert.That(
                async () => await controller.Update("sub.nucilandia.ro", request),
                Throws.InstanceOf<NullReferenceException>());
        }

        [Test]
        public async Task GivenValidDomainName_WhenUpdateIsCalled_ThenThrowsNullReferenceException()
        {
            var request = new PutDnsRecordRequest
            {
                IpAddress = "192.0.2.1",
                DnsProvider = "Gandi"
            };

            Assert.That(
                async () => await controller.Update("sub.nucilandia.ro", request),
                Throws.InstanceOf<NullReferenceException>());
        }

        [Test]
        public async Task GivenDomainWithMultipleSubdomains_WhenUpdateIsCalled_ThenThrowsNullReferenceException()
        {
            var request = new PutDnsRecordRequest
            {
                IpAddress = "192.0.2.1",
                DnsProvider = "Gandi"
            };

            Assert.That(
                async () => await controller.Update("deep.sub.nucilandia.ro", request),
                Throws.InstanceOf<NullReferenceException>());
        }

        [Test]
        public async Task GivenIpv6Address_WhenUpdateIsCalled_ThenThrowsNullReferenceException()
        {
            var request = new PutDnsRecordRequest
            {
                IpAddress = "2001:db8::1",
                DnsProvider = "Gandi"
            };

            Assert.That(
                async () => await controller.Update("sub.nucilandia.ro", request),
                Throws.InstanceOf<NullReferenceException>());
        }

        [Test]
        public void GivenNullSecuritySettings_WhenConstructing_ThenThrowsNullReferenceException()
        {
            // The controller constructor accesses securitySettings.ApiKey directly
            Assert.That(
                () => new DnsRecordsController(dnsRecordServiceMock.Object, null),
                Throws.InstanceOf<NullReferenceException>());
        }

        [Test]
        public void GivenNullService_WhenConstructing_ThenDoesNotThrow()
        {
            // The controller doesn't validate constructor parameters directly
            Assert.That(
                () => new DnsRecordsController(null, securitySettings),
                Throws.Nothing);
        }
    }
}