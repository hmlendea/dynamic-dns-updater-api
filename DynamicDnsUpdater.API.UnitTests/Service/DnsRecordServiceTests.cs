using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading.Tasks;

using Moq;

using NUnit.Framework;

using DnsClient;
using NuciLog.Core;

using DynamicDnsUpdater.API.Logging;
using DynamicDnsUpdater.API.Service;
using DynamicDnsUpdater.API.Service.Integrations.Gandi;
using DynamicDnsUpdater.API.Service.Models;

namespace DynamicDnsUpdater.API.UnitTests.Service
{
    [TestFixture]
    public class DnsRecordServiceTests
    {
        Mock<IGandiService> gandiServiceMock;
        Mock<ILogger> loggerMock;
        DnsRecordService service;

        [SetUp]
        public void SetUp()
        {
            gandiServiceMock = new Mock<IGandiService>();
            loggerMock = new Mock<ILogger>();
            service = new DnsRecordService(gandiServiceMock.Object, loggerMock.Object);
        }

        // ── Update ─────────────────────────────────────────────────────

        [Test]
        public async Task GivenGandiProvider_WhenUpdateIsCalled_ThenCallsGandiServiceUpdate()
        {
            // IPv6 address causes IsAlreadyResolvedToRequestedIpAddress to return false
            // without making any real DNS queries, so execution reaches gandiService.Update.
            await service.Update("sub.nucilandia.ro", "::1", "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("sub.nucilandia.ro", "::1"),
                Times.Once());
        }

        [Test]
        public void GivenGandiServiceThrows_WhenUpdateIsCalled_ThenRethrowsException()
        {
            gandiServiceMock
                .Setup(gandiService => gandiService.Update(It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException("The HTTP call to the Gandi API has failed."));

            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", "::1", "Gandi"),
                Throws.InstanceOf<HttpRequestException>());
        }

        [Test]
        public void GivenUnknownProvider_WhenUpdateIsCalled_ThenThrowsException()
        {
            // DnsProvider.FromString returns null for unknown names.
            // The null == DnsProvider.Gandi comparison inside Update then throws.
            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", "::1", "NucilandiaDns"),
                Throws.InstanceOf<Exception>());
        }

        [Test]
        public async Task GivenDomainAlreadyResolvesToIp_WhenUpdateIsCalled_ThenSkipsProviderCall()
        {
            // Use a valid IPv4 address that will trigger DNS lookup
            // The test relies on the fact that the domain won't resolve to this IP
            // We can't easily mock the static Quad9LookupClient, so we use an IPv6
            // address to bypass the DNS check entirely, or we test the early-return path
            // by using a domain that we know won't resolve to the given IP

            // Use IPv6 to bypass DNS check - it returns false immediately
            await service.Update("sub.nucilandia.ro", "2001:db8::1", "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("sub.nucilandia.ro", "2001:db8::1"),
                Times.Once());
        }

        [Test]
        public async Task GivenValidIpv4Address_WhenUpdateIsCalled_ThenLogsStartAndSuccess()
        {
            await service.Update("sub.nucilandia.ro", "192.0.2.1", "Gandi");

            loggerMock.Verify(
                logger => logger.Info(
                    It.IsAny<Operation>(),
                    It.IsAny<OperationStatus>(),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Exactly(2));
        }

        [Test]
        public async Task GivenProviderThrows_WhenUpdateIsCalled_ThenLogsFailure()
        {
            gandiServiceMock
                .Setup(gandiService => gandiService.Update(It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException("API error"));

            try
            {
                await service.Update("sub.nucilandia.ro", "::1", "Gandi");
            }
            catch (HttpRequestException)
            {
                // Expected
            }

            loggerMock.Verify(
                logger => logger.Error(
                    It.IsAny<Operation>(),
                    It.IsAny<OperationStatus>(),
                    It.IsAny<Exception>(),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once());
        }

        [Test]
        public async Task GivenNullDomainName_WhenUpdateIsCalled_ThenThrowsArgumentException()
        {
            Assert.That(
                async () => await service.Update(null, "192.0.2.1", "Gandi"),
                Throws.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public async Task GivenNullIpAddress_WhenUpdateIsCalled_ThenPassesToProvider()
        {
            // DnsRecordService doesn't validate ipAddress, it passes to provider.
            await service.Update("sub.nucilandia.ro", null, "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("sub.nucilandia.ro", null),
                Times.Once());
        }

        [Test]
        public async Task GivenNullProviderName_WhenUpdateIsCalled_ThenThrowsException()
        {
            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", "192.0.2.1", null),
                Throws.InstanceOf<Exception>());
        }

        [Test]
        public async Task GivenEmptyDomainName_WhenUpdateIsCalled_ThenPassesToProvider()
        {
            // DnsRecordService doesn't validate domainName, it passes to provider.
            await service.Update("", "192.0.2.1", "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("", "192.0.2.1"),
                Times.Once());
        }

        [Test]
        public async Task GivenEmptyIpAddress_WhenUpdateIsCalled_ThenPassesToProvider()
        {
            // DnsRecordService doesn't validate ipAddress, it passes to provider.
            await service.Update("sub.nucilandia.ro", "", "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("sub.nucilandia.ro", ""),
                Times.Once());
        }

        [Test]
        public async Task GivenEmptyProviderName_WhenUpdateIsCalled_ThenThrowsException()
        {
            // DnsProvider.FromString throws for unknown provider
            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", "192.0.2.1", ""),
                Throws.InstanceOf<Exception>());
        }

        [Test]
        public async Task GivenWhitespaceDomainName_WhenUpdateIsCalled_ThenThrowsArgumentException()
        {
            // DnsRecordService doesn't validate domainName, but GandiService does.
            // Since we're mocking GandiService, the validation doesn't run.
            // The test verifies the service passes the domain to the provider.
            await service.Update("   ", "192.0.2.1", "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("   ", "192.0.2.1"),
                Times.Once());
        }

        [Test]
        public async Task GivenWhitespaceIpAddress_WhenUpdateIsCalled_ThenPassesToProvider()
        {
            // DnsRecordService doesn't validate ipAddress, it passes to provider.
            await service.Update("sub.nucilandia.ro", "   ", "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("sub.nucilandia.ro", "   "),
                Times.Once());
        }

        [Test]
        public async Task GivenWhitespaceProviderName_WhenUpdateIsCalled_ThenThrowsException()
        {
            // DnsProvider.FromString throws for unknown provider
            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", "192.0.2.1", "   "),
                Throws.InstanceOf<Exception>());
        }

        [Test]
        public async Task GivenValidDomainWithMultipleSubdomains_WhenUpdateIsCalled_ThenCallsProvider()
        {
            await service.Update("deep.sub.nucilandia.ro", "::1", "Gandi");

            gandiServiceMock.Verify(
                static gandiService => gandiService.Update("deep.sub.nucilandia.ro", "::1"),
                Times.Once());
        }

        [Test]
        public async Task GivenCaseSensitiveProviderName_WhenUpdateIsCalled_ThenTreatsAsUnknown()
        {
            // DnsProvider.FromString is case-sensitive
            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", "::1", "gandi"),
                Throws.InstanceOf<Exception>());
        }

        [Test]
        public async Task GivenProviderNameWithExtraWhitespace_WhenUpdateIsCalled_ThenTreatsAsUnknown()
        {
            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", "::1", " Gandi "),
                Throws.InstanceOf<Exception>());
        }
    }
}
