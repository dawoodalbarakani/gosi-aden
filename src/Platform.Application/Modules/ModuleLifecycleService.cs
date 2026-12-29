using SocialInsurance.Platform.Abstractions.Modules;

namespace SocialInsurance.Platform.Application.Modules;

public sealed record ModuleLifecycleRequest(
    ModuleLifecycleState CurrentState,
    ModuleLifecycleState TargetState,
    bool DependenciesResolved,
    bool MigrationPlanReady,
    bool ApprovalGranted,
    bool HasActiveDependents);

public sealed record ModuleLifecycleResult(
    bool IsAllowed,
    IReadOnlyCollection<ModuleResolutionDiagnostic> Diagnostics);

public static class ModuleLifecycleService
{
    public static ModuleLifecycleResult Evaluate(ModuleLifecycleRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var diagnostics = new List<ModuleResolutionDiagnostic>();

        if (request.CurrentState == request.TargetState)
        {
            diagnostics.Add(new("MODULE_STATE_UNCHANGED", "The module is already in the requested state."));
            return new(false, diagnostics);
        }

        if (request.CurrentState == ModuleLifecycleState.Retired)
        {
            diagnostics.Add(new("MODULE_RETIRED_TERMINAL", "A retired module cannot be reactivated or changed."));
            return new(false, diagnostics);
        }

        var transitionAllowed = (request.CurrentState, request.TargetState) switch
        {
            (ModuleLifecycleState.NotInstalled, ModuleLifecycleState.Installed) => true,
            (ModuleLifecycleState.Installed, ModuleLifecycleState.Active) => true,
            (ModuleLifecycleState.Suspended, ModuleLifecycleState.Active) => true,
            (ModuleLifecycleState.Active, ModuleLifecycleState.Suspended) => true,
            (ModuleLifecycleState.Installed, ModuleLifecycleState.Retired) => true,
            (ModuleLifecycleState.Suspended, ModuleLifecycleState.Retired) => true,
            _ => false
        };

        if (!transitionAllowed)
        {
            diagnostics.Add(new(
                "MODULE_TRANSITION_INVALID",
                $"Transition from '{request.CurrentState}' to '{request.TargetState}' is not permitted."));
            return new(false, diagnostics);
        }

        var requiresDependencies = request.TargetState is ModuleLifecycleState.Installed or ModuleLifecycleState.Active;
        var requiresMigrationPlan = request.TargetState is ModuleLifecycleState.Installed or ModuleLifecycleState.Active or ModuleLifecycleState.Retired;
        var requiresApproval = request.TargetState is ModuleLifecycleState.Installed or ModuleLifecycleState.Active or ModuleLifecycleState.Retired;

        if (requiresDependencies && !request.DependenciesResolved)
        {
            diagnostics.Add(new("MODULE_DEPENDENCIES_UNRESOLVED", "Required module dependencies are not satisfied."));
        }

        if (requiresMigrationPlan && !request.MigrationPlanReady)
        {
            diagnostics.Add(new("MODULE_MIGRATION_PLAN_REQUIRED", "A reviewed migration or retirement plan is required."));
        }

        if (requiresApproval && !request.ApprovalGranted)
        {
            diagnostics.Add(new("MODULE_APPROVAL_REQUIRED", "The requested lifecycle change requires explicit approval."));
        }

        if (request.TargetState == ModuleLifecycleState.Retired && request.HasActiveDependents)
        {
            diagnostics.Add(new("MODULE_RETIREMENT_BLOCKED", "Active modules still depend on this module."));
        }

        return new(diagnostics.Count == 0, diagnostics);
    }
}
