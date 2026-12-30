using Microsoft.AspNetCore.Http;

namespace SocialInsurance.Platform.Infrastructure.Authorization;

public sealed record OrganizationScopeGrant(string ScopeType, Guid ScopeId);

public interface IOrganizationScopeAccessor
{
    IReadOnlyCollection<OrganizationScopeGrant> Grants { get; }
}

public sealed class HttpOrganizationScopeAccessor(IHttpContextAccessor httpContextAccessor)
    : IOrganizationScopeAccessor
{
    public IReadOnlyCollection<OrganizationScopeGrant> Grants =>
        httpContextAccessor.HttpContext?.User
            .FindAll(IdentityClaimTypes.OrganizationScope)
            .Select(claim => claim.Value.Split(':', 2))
            .Where(parts => parts.Length == 2 &&
                            !string.IsNullOrWhiteSpace(parts[0]) &&
                            Guid.TryParse(parts[1], out _))
            .Select(parts => new OrganizationScopeGrant(parts[0].Trim().ToUpperInvariant(), Guid.Parse(parts[1])))
            .Distinct()
            .ToArray() ?? Array.Empty<OrganizationScopeGrant>();
}
