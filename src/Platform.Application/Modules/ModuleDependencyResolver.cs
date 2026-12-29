using SocialInsurance.Platform.Abstractions.Modules;

namespace SocialInsurance.Platform.Application.Modules;

public sealed record ModuleResolutionDiagnostic(string Code, string Message);

public sealed record ModuleResolutionResult(
    bool CanActivate,
    IReadOnlyList<string> ActivationOrder,
    IReadOnlyCollection<ModuleResolutionDiagnostic> Diagnostics);

public static class ModuleDependencyResolver
{
    public static ModuleResolutionResult Resolve(
        IEnumerable<ModuleManifest> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var diagnostics = new List<ModuleResolutionDiagnostic>();
        var manifests = source.ToArray();

        foreach (var manifest in manifests)
        {
            if (string.IsNullOrWhiteSpace(manifest.ModuleId))
            {
                diagnostics.Add(new("MODULE_ID_REQUIRED", "Every module must declare a non-empty module ID."));
            }
        }

        var modules = new Dictionary<string, ModuleManifest>(StringComparer.OrdinalIgnoreCase);
        foreach (var manifest in manifests.Where(x => !string.IsNullOrWhiteSpace(x.ModuleId)))
        {
            if (!modules.TryAdd(manifest.ModuleId, manifest))
            {
                diagnostics.Add(new(
                    "MODULE_ID_DUPLICATE",
                    $"Module ID '{manifest.ModuleId}' is declared more than once."));
            }
        }

        foreach (var manifest in modules.Values)
        {
            if (!Version.TryParse(manifest.Version, out var moduleVersion))
            {
                diagnostics.Add(new(
                    "MODULE_VERSION_INVALID",
                    $"Module '{manifest.ModuleId}' has invalid version '{manifest.Version}'."));
                continue;
            }

            foreach (var dependency in manifest.Dependencies)
            {
                if (string.IsNullOrWhiteSpace(dependency.ModuleId))
                {
                    diagnostics.Add(new(
                        "MODULE_DEPENDENCY_ID_REQUIRED",
                        $"Module '{manifest.ModuleId}' declares a dependency without an ID."));
                    continue;
                }

                if (!modules.TryGetValue(dependency.ModuleId, out var target))
                {
                    if (dependency.IsRequired)
                    {
                        diagnostics.Add(new(
                            "MODULE_DEPENDENCY_MISSING",
                            $"Module '{manifest.ModuleId}' requires missing module '{dependency.ModuleId}'."));
                    }

                    continue;
                }

                if (!Version.TryParse(dependency.MinimumVersion, out var minimumVersion))
                {
                    diagnostics.Add(new(
                        "MODULE_DEPENDENCY_VERSION_INVALID",
                        $"Dependency '{dependency.ModuleId}' of module '{manifest.ModuleId}' has invalid minimum version."));
                    continue;
                }

                if (!Version.TryParse(target.Version, out var targetVersion))
                {
                    diagnostics.Add(new(
                        "MODULE_VERSION_INVALID",
                        $"Dependency module '{target.ModuleId}' has invalid version '{target.Version}'."));
                    continue;
                }

                if (targetVersion < minimumVersion)
                {
                    diagnostics.Add(new(
                        "MODULE_DEPENDENCY_VERSION_UNSATISFIED",
                        $"Module '{manifest.ModuleId}' requires '{dependency.ModuleId}' version {minimumVersion} or later; found {targetVersion}."));
                }
            }
        }

        var activationOrder = new List<string>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var visiting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        bool Visit(string moduleId)
        {
            if (visited.Contains(moduleId))
            {
                return true;
            }

            if (!visiting.Add(moduleId))
            {
                diagnostics.Add(new(
                    "MODULE_DEPENDENCY_CYCLE",
                    $"A dependency cycle includes module '{moduleId}'."));
                return false;
            }

            var manifest = modules[moduleId];
            foreach (var dependency in manifest.Dependencies
                         .Where(x => x.IsRequired && modules.ContainsKey(x.ModuleId))
                         .OrderBy(x => x.ModuleId, StringComparer.OrdinalIgnoreCase))
            {
                if (!Visit(dependency.ModuleId))
                {
                    visiting.Remove(moduleId);
                    return false;
                }
            }

            visiting.Remove(moduleId);
            visited.Add(moduleId);
            activationOrder.Add(moduleId);
            return true;
        }

        foreach (var moduleId in modules.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
        {
            if (!Visit(moduleId))
            {
                break;
            }
        }

        var canActivate = diagnostics.Count == 0;
        return new ModuleResolutionResult(
            canActivate,
            canActivate ? activationOrder : Array.Empty<string>(),
            diagnostics);
    }
}
