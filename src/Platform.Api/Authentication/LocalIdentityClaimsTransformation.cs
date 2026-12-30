using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Infrastructure.Identity;

namespace SocialInsurance.Platform.Api.Authentication;

/// <summary>
/// Replaces externally supplied authorization claims with permissions and scopes
/// resolved from the installation's local identity database.
/// </summary>
public sealed class LocalIdentityClaimsTransformation(IServiceProvider services)
    : IClaimsTransformation
{
    public const string LocalUserIdClaim = "local_user_id";
    public const string OrganizationScopeClaim = "organization_scope";
    private const string TransformedClaim = "social_insurance_identity_resolved";

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        if (principal.HasClaim(TransformedClaim, "true"))
        {
            return principal;
        }

        var transformed = new ClaimsPrincipal(
            principal.Identities.Select(identity => new ClaimsIdentity(identity)));

        foreach (var identity in transformed.Identities)
        {
            foreach (var claim in identity.FindAll(PermissionClaims.Permission).ToArray())
            {
                identity.RemoveClaim(claim);
            }

            foreach (var claim in identity.FindAll(LocalUserIdClaim).ToArray())
            {
                identity.RemoveClaim(claim);
            }

            foreach (var claim in identity.FindAll(OrganizationScopeClaim).ToArray())
            {
                identity.RemoveClaim(claim);
            }
        }

        var authenticatedIdentity = transformed.Identities.FirstOrDefault(identity => identity.IsAuthenticated);
        if (authenticatedIdentity is null)
        {
            return transformed;
        }

        var resolver = services.GetService<ILocalIdentityResolver>();
        var issuer = principal.FindFirst("iss")?.Value;
        var subject = principal.FindFirst("sub")?.Value;

        if (resolver is not null &&
            !string.IsNullOrWhiteSpace(issuer) &&
            !string.IsNullOrWhiteSpace(subject))
        {
            var localIdentity = await resolver.ResolveAsync(issuer, subject);
            if (localIdentity is not null)
            {
                authenticatedIdentity.AddClaim(new Claim(
                    LocalUserIdClaim,
                    localIdentity.UserId.ToString("D")));

                foreach (var permission in localIdentity.PermissionKeys.Distinct(StringComparer.Ordinal))
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                    {
                        authenticatedIdentity.AddClaim(new Claim(PermissionClaims.Permission, permission));
                    }
                }

                foreach (var scope in localIdentity.OrganizationScopes)
                {
                    authenticatedIdentity.AddClaim(new Claim(
                        OrganizationScopeClaim,
                        $"{scope.ScopeType}:{scope.ScopeId:D}"));
                }
            }
        }

        authenticatedIdentity.AddClaim(new Claim(TransformedClaim, "true"));
        return transformed;
    }
}
