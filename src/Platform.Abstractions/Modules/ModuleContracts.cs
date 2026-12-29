namespace SocialInsurance.Platform.Abstractions.Modules;

public enum ModuleLifecycleState
{
    NotInstalled,
    Installed,
    Active,
    Suspended,
    Retired
}

public sealed record ModuleDependency(
    string ModuleId,
    string MinimumVersion,
    bool IsRequired = true);

public sealed record ModuleManifest(
    string ModuleId,
    string DisplayName,
    string Version,
    string ManifestSchemaVersion,
    IReadOnlyCollection<ModuleDependency> Dependencies,
    IReadOnlyCollection<string> Capabilities);

public sealed record ModuleStatus(
    string ModuleId,
    string InstalledVersion,
    ModuleLifecycleState State);

public interface IModuleCatalog
{
    Task<IReadOnlyCollection<ModuleManifest>> GetAvailableAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ModuleStatus>> GetInstalledAsync(
        CancellationToken cancellationToken = default);
}
