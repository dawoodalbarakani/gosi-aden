namespace SocialInsurance.Platform.Infrastructure.Identity;

public interface ILocalIdentityResolver
{
    Task<LocalIdentitySnapshot?> ResolveAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default);
}

public sealed record LocalIdentitySnapshot(
    Guid UserId,
    IReadOnlyCollection<string> PermissionKeys,
    IReadOnlyCollection<OrganizationScopeClaim> OrganizationScopes);

public sealed record OrganizationScopeClaim(string ScopeType, Guid ScopeId);
