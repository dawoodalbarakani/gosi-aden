namespace SocialInsurance.Platform.Abstractions.Configuration;

public enum ConfigurationPackageState
{
    Draft,
    Validating,
    Approved,
    Scheduled,
    Active,
    Superseded,
    Archived
}

public sealed record ConfigurationPackageSummary(
    Guid Id,
    string PackageType,
    int Version,
    string SchemaVersion,
    ConfigurationPackageState State,
    DateTimeOffset? EffectiveFrom,
    DateTimeOffset? EffectiveTo,
    string ContentHash);

public sealed record ConfigurationDiagnostic(
    string Code,
    string Message,
    string Severity,
    string? JsonPath = null);

public sealed record ConfigurationValidationResult(
    bool IsValid,
    IReadOnlyCollection<ConfigurationDiagnostic> Diagnostics);

public interface IConfigurationPackageReader
{
    Task<ConfigurationPackageSummary?> GetActiveAsync(
        string packageType,
        CancellationToken cancellationToken = default);
}
