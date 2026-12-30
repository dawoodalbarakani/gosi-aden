using Microsoft.AspNetCore.Authorization;

namespace SocialInsurance.Platform.Infrastructure.Authorization;

public sealed class OrganizationScopeAuthorizationHandler
    : AuthorizationHandler<OrganizationScopeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrganizationScopeRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true &&
            context.User.HasClaim(claim =>
                claim.Type == IdentityClaimTypes.LocalUserId &&
                Guid.TryParse(claim.Value, out _)) &&
            context.User.HasClaim(claim =>
                claim.Type == IdentityClaimTypes.OrganizationScope &&
                string.Equals(
                    claim.Value,
                    $"{requirement.ScopeType}:{requirement.ScopeId:D}",
                    StringComparison.Ordinal)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
