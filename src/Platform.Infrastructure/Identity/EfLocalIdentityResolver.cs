using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SocialInsurance.Platform.Infrastructure.Identity;

public sealed class EfLocalIdentityResolver(
    UserManager<ApplicationUser> userManager,
    IdentityPlatformDbContext dbContext) : ILocalIdentityResolver
{
    public async Task<LocalIdentitySnapshot?> ResolveAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(subject) ||
            subject.Length > 512)
        {
            return null;
        }

        var user = await userManager.FindByLoginAsync(LocalLoginProvider.FromIssuer(issuer), subject)
            ?? await userManager.FindByLoginAsync(OidcLoginProvider.FromIssuer(issuer), subject);

        if (user is null || !user.IsEnabled)
            return null;

        var permissionKeys = await (
            from userRole in dbContext.UserRoles
            join grant in dbContext.RolePermissionGrants on userRole.RoleId equals grant.RoleId
            where userRole.UserId == user.Id
            select grant.PermissionKey)
            .Distinct()
            .ToListAsync(cancellationToken);

        var scopes = await dbContext.UserOrganizationScopes
            .AsNoTracking()
            .Where(scope => scope.UserId == user.Id)
            .Select(scope => new OrganizationScopeClaim(scope.ScopeType, scope.ScopeId))
            .ToListAsync(cancellationToken);

        return new LocalIdentitySnapshot(user.Id, permissionKeys, scopes);
    }
}
