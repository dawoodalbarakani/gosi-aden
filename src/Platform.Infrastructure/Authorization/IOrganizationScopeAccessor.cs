using Microsoft.AspNetCore.Http;
namespace SocialInsurance.Platform.Infrastructure.Authorization;

public interface IOrganizationScopeAccessor
{
    IReadOnlyCollection<Guid> ScopeIds { get; }
}

public sealed class HttpOrganizationScopeAccessor(IHttpContextAccessor httpContextAccessor)
    : IOrganizationScopeAccessor
{
    public IReadOnlyCollection<Guid> ScopeIds =>
        httpContextAccessor.HttpContext?.User
            .FindAll(IdentityClaimTypes.OrganizationScope)
            .Select(claim => claim.Value.Split(':', 2))
            .Where(parts => parts.Length == 2 && Guid.TryParse(parts[1], out _))
            .Select(parts => Guid.Parse(parts[1]))
            .Distinct()
            .ToArray() ?? Array.Empty<Guid>();
}
