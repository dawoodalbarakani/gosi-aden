using SocialInsurance.Platform.Abstractions.Configuration;

namespace SocialInsurance.Platform.Application.Configuration;

public sealed class ConfigurationPackageValidationService(
    IEnumerable<IConfigurationPayloadValidator> validators)
{
    private readonly IReadOnlyCollection<IConfigurationPayloadValidator> _validators =
        validators?.ToArray() ?? throw new ArgumentNullException(nameof(validators));

    public ConfigurationValidationResult Validate(ConfigurationPackageDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        var diagnostics = new List<ConfigurationDiagnostic>();

        if (string.IsNullOrWhiteSpace(draft.PackageType))
        {
            diagnostics.Add(Error("CONFIGURATION_PACKAGE_TYPE_REQUIRED", "Package type is required."));
        }

        if (draft.Version < 1)
        {
            diagnostics.Add(Error("CONFIGURATION_VERSION_INVALID", "Package version must be greater than zero."));
        }

        if (string.IsNullOrWhiteSpace(draft.SchemaVersion))
        {
            diagnostics.Add(Error("CONFIGURATION_SCHEMA_VERSION_REQUIRED", "Schema version is required."));
        }

        if (draft.EffectiveFrom is not null &&
            draft.EffectiveTo is not null &&
            draft.EffectiveTo <= draft.EffectiveFrom)
        {
            diagnostics.Add(Error(
                "CONFIGURATION_EFFECTIVE_DATE_INVALID",
                "Effective-to must be later than effective-from."));
        }

        if (draft.Payload.ValueKind != System.Text.Json.JsonValueKind.Object)
        {
            diagnostics.Add(Error(
                "CONFIGURATION_PAYLOAD_OBJECT_REQUIRED",
                "Configuration payload must be a JSON object.",
                "$"));
        }
        else if (!string.IsNullOrWhiteSpace(draft.PackageType) &&
                 !string.IsNullOrWhiteSpace(draft.SchemaVersion))
        {
            var validator = _validators.SingleOrDefault(x =>
                x.Supports(draft.PackageType, draft.SchemaVersion));

            if (validator is null)
            {
                diagnostics.Add(Error(
                    "CONFIGURATION_SCHEMA_UNSUPPORTED",
                    $"No validator is registered for '{draft.PackageType}' schema '{draft.SchemaVersion}'."));
            }
            else
            {
                diagnostics.AddRange(validator.Validate(draft.Payload));
            }
        }

        return new ConfigurationValidationResult(
            diagnostics.All(x => !string.Equals(x.Severity, "error", StringComparison.OrdinalIgnoreCase)),
            diagnostics);
    }

    private static ConfigurationDiagnostic Error(
        string code,
        string message,
        string? jsonPath = null) =>
        new(code, message, "error", jsonPath);
}
