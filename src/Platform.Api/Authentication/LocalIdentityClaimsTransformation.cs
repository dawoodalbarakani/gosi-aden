using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Infrastructure.Identity;

namespace SocialInsurance.Platform.Api.Authentication;

/// <summary>
/// Converts a validated external token into a locally authorized principal.
/// An external token without an enabled local account is anonymous to this application.
/// </summary>
public sealed class LocalIdentityClaimsTransformation(ILocalIdentityResolver resolver)
    : IClaimsTransformation
{
    private const string TransformationMarker = "social_insurance_identity_resolved";

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var identities = principal.Identities
            .Select(identity => new ClaimsIdentity(
                identity.Claims.Where(claim =>
                    claim.Type != IdentityClaimTypes.Permission &&
                    claim.Type != IdentityClaimTypes.LocalUserId &&
                    claim.Type != IdentityClaimTypes.OrganizationScope &&
                    claim.Type != TransformationMarker),
                identity.AuthenticationType,
                identity.NameClaimType,
                identity.RoleClaimType))
            .ToArray();

        var transformed = new ClaimsPrincipal(identities);
        var authenticatedIdentity = identities.FirstOrDefault(identity => identity.IsAuthenticated);
        if (authenticatedIdentity is null)
        {
            return transformed;
        }

        var issuer = principal.FindFirst("iss")?.Value;
        var subject = principal.FindFirst("sub")?.Value;
        LocalIdentitySnapshot? localIdentity = null;

        if (!string.IsNullOrWhiteSpace(issuer) && !string.IsNullOrWhiteSpace(subject))
        {
            localIdentity = await resolver.ResolveAsync(issuer, subject);
        }

        if (localIdentity is null)
        {
            var anonymousIdentities = identities.Select(identity =>
                identity.IsAuthenticated
                    ? new ClaimsIdentity(identity.Claims, null, identity.NameClaimType, identity.RoleClaimType)
                    : identity);
            return new ClaimsPrincipal(anonymousIdentities);
        }

        authenticatedIdentity.AddClaim(new Claim(
            IdentityClaimTypes.LocalUserId,
            localIdentity.UserId.ToString("D")));

        foreach (var permission in localIdentity.PermissionKeys.Distinct(StringComparer.Ordinal))
        {
            if (!string.IsNullOrWhiteSpace(permission))
            {
                authenticatedIdentity.AddClaim(new Claim(IdentityClaimTypes.Permission, permission));
            }
        }

        foreach (var scope in localIdentity.OrganizationScopes)
        {
            authenticatedIdentity.AddClaim(new Claim(
                IdentityClaimTypes.OrganizationScope,
                $"{scope.ScopeType}:{scope.ScopeId:D}"));
        }

        return transformed;
    }
}
