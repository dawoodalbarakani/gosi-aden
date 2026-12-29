using SocialInsurance.Platform.Abstractions.Modules;
using SocialInsurance.Platform.Application.Modules;
using Xunit;

namespace Platform.Api.Tests;

public sealed class ModuleLifecycleServiceTests
{
    [Fact]
    public void Activation_requires_dependencies_migration_plan_and_approval()
    {
        var result = ModuleLifecycleService.Evaluate(new ModuleLifecycleRequest(
            ModuleLifecycleState.Installed,
            ModuleLifecycleState.Active,
            DependenciesResolved: true,
            MigrationPlanReady: false,
            ApprovalGranted: false,
            HasActiveDependents: false));

        Assert.False(result.IsAllowed);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_MIGRATION_PLAN_REQUIRED");
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_APPROVAL_REQUIRED");
    }

    [Fact]
    public void Installation_requires_explicit_approval()
    {
        var result = ModuleLifecycleService.Evaluate(new ModuleLifecycleRequest(
            ModuleLifecycleState.NotInstalled,
            ModuleLifecycleState.Installed,
            DependenciesResolved: true,
            MigrationPlanReady: true,
            ApprovalGranted: false,
            HasActiveDependents: false));

        Assert.False(result.IsAllowed);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_APPROVAL_REQUIRED");
    }

    [Fact]
    public void Retirement_is_blocked_when_active_modules_depend_on_it()
    {
        var result = ModuleLifecycleService.Evaluate(new ModuleLifecycleRequest(
            ModuleLifecycleState.Suspended,
            ModuleLifecycleState.Retired,
            DependenciesResolved: true,
            MigrationPlanReady: true,
            ApprovalGranted: true,
            HasActiveDependents: true));

        Assert.False(result.IsAllowed);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_RETIREMENT_BLOCKED");
    }

    [Fact]
    public void Active_module_must_be_suspended_before_retirement()
    {
        var result = ModuleLifecycleService.Evaluate(new ModuleLifecycleRequest(
            ModuleLifecycleState.Active,
            ModuleLifecycleState.Retired,
            DependenciesResolved: true,
            MigrationPlanReady: true,
            ApprovalGranted: true,
            HasActiveDependents: false));

        Assert.False(result.IsAllowed);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_TRANSITION_INVALID");
    }

    [Fact]
    public void Retired_module_is_terminal()
    {
        var result = ModuleLifecycleService.Evaluate(new ModuleLifecycleRequest(
            ModuleLifecycleState.Retired,
            ModuleLifecycleState.Active,
            DependenciesResolved: true,
            MigrationPlanReady: true,
            ApprovalGranted: true,
            HasActiveDependents: false));

        Assert.False(result.IsAllowed);
        Assert.Contains(result.Diagnostics, x => x.Code == "MODULE_RETIRED_TERMINAL");
    }
}
