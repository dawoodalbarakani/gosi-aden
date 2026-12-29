using System.Text.Json;
using SocialInsurance.Platform.Abstractions.Configuration;
using SocialInsurance.Platform.Application.Configuration;
using Xunit;

namespace Platform.Api.Tests;

public sealed class ConfigurationPackageValidationServiceTests
{
    [Fact]
    public void Accepts_a_supported_package_with_a_valid_effective_period()
    {
        var service = CreateService();
        using var payload = JsonDocument.Parse("""{"defaultLanguage":"ar","timeZone":"Asia/Aden"}""");

        var result = service.Validate(new ConfigurationPackageDraft(
            "institution", 1, "1.0", DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            DateTimeOffset.Parse("2027-01-01T00:00:00Z"), payload.RootElement));

        Assert.True(result.IsValid);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void Rejects_an_unknown_schema_version()
    {
        var service = CreateService();
        using var payload = JsonDocument.Parse("""{"name":"Example Institution"}""");

        var result = service.Validate(new ConfigurationPackageDraft(
            "institution", 1, "9.0", null, null, payload.RootElement));

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, x => x.Code == "CONFIGURATION_SCHEMA_UNSUPPORTED");
    }

    [Fact]
    public void Rejects_an_invalid_effective_period()
    {
        var service = CreateService();
        using var payload = JsonDocument.Parse("""{"defaultLanguage":"ar"}""");

        var result = service.Validate(new ConfigurationPackageDraft(
            "institution", 1, "1.0", DateTimeOffset.Parse("2027-01-01T00:00:00Z"),
            DateTimeOffset.Parse("2026-01-01T00:00:00Z"), payload.RootElement));

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, x => x.Code == "CONFIGURATION_EFFECTIVE_DATE_INVALID");
    }

    [Fact]
    public void Rejects_non_object_payloads()
    {
        var service = CreateService();
        using var payload = JsonDocument.Parse("""["not","an","object"]""");

        var result = service.Validate(new ConfigurationPackageDraft(
            "institution", 1, "1.0", null, null, payload.RootElement));

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, x => x.Code == "CONFIGURATION_PAYLOAD_OBJECT_REQUIRED");
    }

    private static ConfigurationPackageValidationService CreateService() =>
        new([new InstitutionSchemaValidator()]);

    private sealed class InstitutionSchemaValidator : IConfigurationPayloadValidator
    {
        public bool Supports(string packageType, string schemaVersion) =>
            packageType == "institution" && schemaVersion == "1.0";

        public IReadOnlyCollection<ConfigurationDiagnostic> Validate(JsonElement payload)
        {
            var diagnostics = new List<ConfigurationDiagnostic>();
            if (!payload.TryGetProperty("defaultLanguage", out var language) ||
                language.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(language.GetString()))
            {
                diagnostics.Add(new(
                    "INSTITUTION_DEFAULT_LANGUAGE_REQUIRED",
                    "A default language is required.",
                    "error",
                    "$.defaultLanguage"));
            }

            return diagnostics;
        }
    }
}
