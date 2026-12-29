using SocialInsurance.Platform.Abstractions.Modules;
using SocialInsurance.Platform.Application.Modules;
using Xunit;

namespace Platform.Api.Tests;

public sealed class ModuleDependencyResolverTests
{
    [Fact]
    public void Rejects_a_missing_required_dependency()
    {
        var manifests = new[]
        {
            Manifest("contributions", new ModuleDependency("insured-registry", "1.0.0"))
        };

        var result = ModuleDependencyResolver.Resolve(manifests);

        Assert.False(result.CanActivate);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_DEPENDENCY_MISSING");
    }

    [Fact]
    public void Resolves_dependencies_before_dependent_module()
    {
        var manifests = new[]
        {
            Manifest("contributions", new ModuleDependency("insured-registry", "1.0.0")),
            Manifest("insured-registry")
        };

        var result = ModuleDependencyResolver.Resolve(manifests);

        Assert.True(result.CanActivate);
        Assert.Equal(new[] { "insured-registry", "contributions" }, result.ActivationOrder);
    }

    [Fact]
    public void Rejects_dependency_below_minimum_version()
    {
        var manifests = new[]
        {
            Manifest("contributions", new ModuleDependency("insured-registry", "2.0.0")),
            Manifest("insured-registry", version: "1.9.0")
        };

        var result = ModuleDependencyResolver.Resolve(manifests);

        Assert.False(result.CanActivate);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_DEPENDENCY_VERSION_UNSATISFIED");
    }

    [Fact]
    public void Rejects_dependency_cycles()
    {
        var manifests = new[]
        {
            Manifest("module-a", new ModuleDependency("module-b", "1.0.0")),
            Manifest("module-b", new ModuleDependency("module-a", "1.0.0"))
        };

        var result = ModuleDependencyResolver.Resolve(manifests);

        Assert.False(result.CanActivate);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_DEPENDENCY_CYCLE");
    }

    private static ModuleManifest Manifest(
        string id,
        params ModuleDependency[] dependencies) =>
        Manifest(id, dependencies, "1.0.0");

    private static ModuleManifest Manifest(
        string id,
        ModuleDependency[] dependencies,
        string version) =>
        new(id, id, version, "1.0", dependencies, Array.Empty<string>());
}
