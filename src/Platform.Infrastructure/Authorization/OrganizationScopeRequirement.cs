using Microsoft.AspNetCore.Authorization;

namespace SocialInsurance.Platform.Infrastructure.Authorization;

public sealed class OrganizationScopeRequirement(string scopeType, Guid scopeId) : IAuthorizationRequirement
{
    public string ScopeType { get; } = scopeType;
    public Guid ScopeId { get; } = scopeId;
}
