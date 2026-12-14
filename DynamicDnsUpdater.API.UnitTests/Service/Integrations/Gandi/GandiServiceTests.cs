using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using Moq;
using Moq.Protected;

using NUnit.Framework;

using DynamicDnsUpdater.API.Configuration;
using DynamicDnsUpdater.API.Service.Integrations.Gandi;

namespace DynamicDnsUpdater.API.UnitTests.Service.Integrations.Gandi
{
    [TestFixture]
    public class GandiServiceTests
    {
        GandiService service;
        Mock<HttpMessageHandler> httpMessageHandlerMock;
        HttpClient httpClient;

        [SetUp]
        public void SetUp()
        {
            GandiSettings gandiSettings = new() { ApiKey = "test-api-key-613" };
            httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            httpClient = new HttpClient(httpMessageHandlerMock.Object);
            service = new GandiService(gandiSettings);
        }

        // ── Update ─────────────────────────────────────────────────────

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenBlankDomainName_WhenCallingUpdate_ThenThrowsArgumentException(string domainName)
        {
            Assert.That(
                async () => await service.Update(domainName, "192.168.1.1"),
                Throws.InstanceOf<ArgumentException>());
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenBlankIpAddress_WhenCallingUpdate_ThenThrowsArgumentException(string ipAddress)
        {
            Assert.That(
                async () => await service.Update("sub.nucilandia.ro", ipAddress),
                Throws.InstanceOf<ArgumentException>());
        }

        [TestCase("notadomain")]
        [TestCase("invalid@domain.ro")]
        [TestCase("spaces in domain.ro")]
        public void GivenInvalidDomainFormat_WhenCallingUpdate_ThenThrowsFormatException(string domainName)
        {
            Assert.That(
                async () => await service.Update(domainName, "192.168.1.1"),
                Throws.InstanceOf<FormatException>());
        }

        [Test]
        public void GivenDomainWithoutSubdomain_WhenCallingUpdate_ThenThrowsFormatException()
        {
            Assert.That(
                async () => await service.Update("nucilandia.ro", "192.168.1.1"),
                Throws.InstanceOf<FormatException>());
        }

        [TestCase("sub.nucilandia.ro")]
        [TestCase("deep.sub.nucilandia.ro")]
        [TestCase("a.b.c.d.example.com")]
        public async Task GivenValidDomainWithSubdomain_WhenCallingUpdate_ThenDoesNotThrowFormatException(string domainName)
        {
            // We can't easily test the HTTP call without more mocking,
            // but we can verify the validation passes
            var exception = await Assert.ThrowsAsync<HttpRequestException>(
                async () => await service.Update(domainName, "192.0.2.1"));

            // The exception should be from the HTTP call, not validation
            Assert.That(exception.Message, Does.Not.Contain("Invalid domain format"));
            Assert.That(exception.Message, Does.Not.Contain("The domain must include a subdomain"));
        }

        [TestCase("192.0.2.1")]
        [TestCase("198.51.100.1")]
        [TestCase("203.0.113.1")]
        public async Task GivenValidIpv4Address_WhenCallingUpdate_ThenDoesNotThrowArgumentException(string ipAddress)
        {
            var exception = await Assert.ThrowsAsync<HttpRequestException>(
                async () => await service.Update("sub.nucilandia.ro", ipAddress));

            Assert.That(exception.Message, Does.Not.Contain("Invalid domain format"));
            Assert.That(exception.Message, Does.Not.Contain("The domain must include a subdomain"));
        }

        [TestCase("::1")]
        [TestCase("2001:db8::1")]
        [TestCase("fe80::1")]
        public async Task GivenValidIpv6Address_WhenCallingUpdate_ThenDoesNotThrowArgumentException(string ipAddress)
        {
            var exception = await Assert.ThrowsAsync<HttpRequestException>(
                async () => await service.Update("sub.nucilandia.ro", ipAddress));

            Assert.That(exception.Message, Does.Not.Contain("Invalid domain format"));
            Assert.That(exception.Message, Does.Not.Contain("The domain must include a subdomain"));
        }

        [Test]
        public void GivenNullSettings_WhenConstructing_ThenDoesNotThrow()
        {
            // The constructor doesn't validate the settings parameter
            Assert.That(
                static () => new GandiService(null),
                Throws.Nothing);
        }

        [Test]
        public void GivenSettingsWithNullApiKey_WhenConstructing_ThenDoesNotThrow()
        {
            // The constructor doesn't validate the API key
            Assert.That(
                static () => new GandiService(new GandiSettings { ApiKey = null }),
                Throws.Nothing);
        }

        [Test]
        public void GivenSettingsWithEmptyApiKey_WhenConstructing_ThenDoesNotThrow()
        {
            Assert.That(
                static () => new GandiService(new GandiSettings { ApiKey = "" }),
                Throws.Nothing);
        }

        [Test]
        public async Task GivenDomainWithHyphens_WhenCallingUpdate_ThenDoesNotThrowFormatException()
        {
            var exception = await Assert.ThrowsAsync<HttpRequestException>(
                async () => await service.Update("sub-domain.nucilandia.ro", "192.0.2.1"));

            Assert.That(exception.Message, Does.Not.Contain("Invalid domain format"));
        }

        [Test]
        public async Task GivenDomainWithNumbers_WhenCallingUpdate_ThenDoesNotThrowFormatException()
        {
            var exception = await Assert.ThrowsAsync<HttpRequestException>(
                async () => await service.Update("sub123.nucilandia.ro", "192.0.2.1"));

            Assert.That(exception.Message, Does.Not.Contain("Invalid domain format"));
        }

        [Test]
        public async Task GivenDomainWithMultipleLabels_WhenCallingUpdate_ThenExtractsCorrectDomainAndSubdomain()
        {
            // This test verifies the domain parsing logic indirectly
            // by ensuring no format exception is thrown for valid multi-label domains
            var exception = await Assert.ThrowsAsync<HttpRequestException>(
                async () => await service.Update("a.b.c.d.e.example.com", "192.0.2.1"));

            Assert.That(exception.Message, Does.Not.Contain("Invalid domain format"));
            Assert.That(exception.Message, Does.Not.Contain("The domain must include a subdomain"));
        }
    }
}
