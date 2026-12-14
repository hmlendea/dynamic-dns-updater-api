using System;

using NUnit.Framework;

using DynamicDnsUpdater.API.Configuration;

namespace DynamicDnsUpdater.API.UnitTests.Configuration
{
    [TestFixture]
    public class SecuritySettingsTests
    {
        // ── Default Values ─────────────────────────────────────────────

        [Test]
        public void GivenNewSettings_WhenCreated_ThenApiKeyIsNull()
        {
            var settings = new SecuritySettings();

            Assert.That(settings.ApiKey, Is.Null);
        }

        // ── Property Assignment ────────────────────────────────────────

        [Test]
        public void GivenApiKey_WhenSetting_ThenGetsSameValue()
        {
            var settings = new SecuritySettings();
            settings.ApiKey = "test-api-key-613";

            Assert.That(settings.ApiKey, Is.EqualTo("test-api-key-613"));
        }

        [Test]
        public void GivenEmptyString_WhenSettingApiKey_ThenGetsEmptyString()
        {
            var settings = new SecuritySettings();
            settings.ApiKey = "";

            Assert.That(settings.ApiKey, Is.EqualTo(""));
        }

        [Test]
        public void GivenWhitespace_WhenSettingApiKey_ThenGetsWhitespace()
        {
            var settings = new SecuritySettings();
            settings.ApiKey = "   ";

            Assert.That(settings.ApiKey, Is.EqualTo("   "));
        }

        [Test]
        public void GivenNull_WhenSettingApiKey_ThenGetsNull()
        {
            var settings = new SecuritySettings();
            settings.ApiKey = null;

            Assert.That(settings.ApiKey, Is.Null);
        }

        // ── Object Initializer ─────────────────────────────────────────

        [Test]
        public void GivenObjectInitializer_WhenCreating_ThenSetsApiKey()
        {
            var settings = new SecuritySettings { ApiKey = "test-api-key-613" };

            Assert.That(settings.ApiKey, Is.EqualTo("test-api-key-613"));
        }
    }
}