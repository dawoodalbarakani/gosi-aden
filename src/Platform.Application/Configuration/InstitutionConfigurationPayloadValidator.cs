using System.Text.Json;
using SocialInsurance.Platform.Abstractions.Configuration;

namespace SocialInsurance.Platform.Application.Configuration;

public sealed class InstitutionConfigurationPayloadValidator : IConfigurationPayloadValidator
{
    public bool Supports(string packageType, string schemaVersion) =>
        string.Equals(packageType, "institution", StringComparison.OrdinalIgnoreCase) &&
        string.Equals(schemaVersion, "1.0", StringComparison.Ordinal);

    public IReadOnlyCollection<ConfigurationDiagnostic> Validate(JsonElement payload)
    {
        var diagnostics = new List<ConfigurationDiagnostic>();
        RequireString(payload, "officialName", "INSTITUTION_OFFICIAL_NAME_REQUIRED", diagnostics);
        RequireString(payload, "countryCode", "INSTITUTION_COUNTRY_CODE_REQUIRED", diagnostics);
        RequireString(payload, "jurisdictionCode", "INSTITUTION_JURISDICTION_REQUIRED", diagnostics);
        RequireString(payload, "defaultLanguage", "INSTITUTION_DEFAULT_LANGUAGE_REQUIRED", diagnostics);
        RequireString(payload, "timeZone", "INSTITUTION_TIME_ZONE_REQUIRED", diagnostics);

        if (payload.TryGetProperty("countryCode", out var countryCode) &&
            countryCode.ValueKind == JsonValueKind.String &&
            countryCode.GetString() is { } code &&
            (code.Length != 2 || code.Any(character => character is < 'A' or > 'Z')))
        {
            diagnostics.Add(new(
                "INSTITUTION_COUNTRY_CODE_INVALID",
                "Country code must be a two-letter uppercase ISO-style code.",
                "error",
                "$.countryCode"));
        }

        return diagnostics;
    }

    private static void RequireString(
        JsonElement payload,
        string propertyName,
        string code,
        ICollection<ConfigurationDiagnostic> diagnostics)
    {
        if (!payload.TryGetProperty(propertyName, out var value) ||
            value.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(value.GetString()))
        {
            diagnostics.Add(new(
                code,
                $"A non-empty '{propertyName}' value is required.",
                "error",
                $"$.{propertyName}"));
        }
    }
}
