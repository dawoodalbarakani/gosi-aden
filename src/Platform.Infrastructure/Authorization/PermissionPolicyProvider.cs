using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace SocialInsurance.Platform.Infrastructure.Authorization;

public sealed class PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public const string PolicyPrefix = "Permission:";
    public const string OrganizationScopePolicyPrefix = "OrganizationScope:";

    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(PolicyPrefix, StringComparison.Ordinal))
        {
            var permission = policyName[PolicyPrefix.Length..].Trim();
            if (permission.Length == 0)
            {
                return Task.FromResult<AuthorizationPolicy?>(null);
            }

            return Task.FromResult<AuthorizationPolicy?>(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(permission))
                .Build());
        }

        if (policyName.StartsWith(OrganizationScopePolicyPrefix, StringComparison.Ordinal))
        {
            var parts = policyName[OrganizationScopePolicyPrefix.Length..].Split(':', 2);
            if (parts.Length != 2 ||
                string.IsNullOrWhiteSpace(parts[0]) ||
                parts[0].Length > 32 ||
                !Guid.TryParse(parts[1], out var scopeId))
            {
                return Task.FromResult<AuthorizationPolicy?>(null);
            }

            return Task.FromResult<AuthorizationPolicy?>(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new OrganizationScopeRequirement(parts[0], scopeId))
                .Build());
        }

        return base.GetPolicyAsync(policyName);
    }
}
