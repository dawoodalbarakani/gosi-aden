using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using SocialInsurance.Platform.Api.Authentication;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Infrastructure.Identity;
using Xunit;

namespace Platform.Api.Tests;

public sealed class LocalIdentityClaimsTransformationTests
{
    [Fact]
    public async Task Transformation_removes_external_permissions_and_anonymizes_unmapped_user()
    {
        var principal = CreatePrincipal(
            new Claim(IdentityClaimTypes.Permission, "system.admin"),
            new Claim(IdentityClaimTypes.LocalUserId, Guid.NewGuid().ToString()),
            new Claim(IdentityClaimTypes.OrganizationScope, $"branch:{Guid.NewGuid()}"));

        var transformed = await CreateTransformation(null).TransformAsync(principal);

        Assert.False(transformed.Identity?.IsAuthenticated);
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == IdentityClaimTypes.Permission);
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == IdentityClaimTypes.LocalUserId);
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == IdentityClaimTypes.OrganizationScope);
    }

    [Fact]
    public async Task Forged_transformation_marker_cannot_bypass_local_resolution()
    {
        var principal = CreatePrincipal(
            new Claim("social_insurance_identity_resolved", "true"),
            new Claim(IdentityClaimTypes.Permission, "system.admin"));

        var transformed = await CreateTransformation(null).TransformAsync(principal);

        Assert.False(transformed.Identity?.IsAuthenticated);
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == IdentityClaimTypes.Permission);
    }

    [Fact]
    public async Task Transformation_adds_only_local_permissions_and_scopes()
    {
        var userId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var resolver = new FakeResolver(new LocalIdentitySnapshot(
            userId,
            ["contributions.read", "contributions.read"],
            [new OrganizationScopeClaim("branch", branchId)]));
        var principal = CreatePrincipal(
            new Claim(IdentityClaimTypes.Permission, "system.admin"));

        var transformed = await CreateTransformation(resolver).TransformAsync(principal);

        Assert.True(transformed.Identity?.IsAuthenticated);
        Assert.DoesNotContain(transformed.Claims, claim =>
            claim.Type == IdentityClaimTypes.Permission && claim.Value == "system.admin");
        Assert.Contains(transformed.Claims, claim =>
            claim.Type == IdentityClaimTypes.Permission && claim.Value == "contributions.read");
        Assert.Single(transformed.Claims, claim =>
            claim.Type == IdentityClaimTypes.Permission && claim.Value == "contributions.read");
        Assert.Contains(transformed.Claims, claim =>
            claim.Type == IdentityClaimTypes.LocalUserId &&
            claim.Value == userId.ToString("D"));
        Assert.Contains(transformed.Claims, claim =>
            claim.Type == IdentityClaimTypes.OrganizationScope &&
            claim.Value == $"branch:{branchId:D}");
    }

    [Fact]
    public async Task Transformation_does_not_resolve_without_issuer_and_subject()
    {
        var resolver = new FakeResolver(new LocalIdentitySnapshot(Guid.NewGuid(), ["admin"], []));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("sub", "external-subject")],
            authenticationType: "Bearer"));

        var transformed = await CreateTransformation(resolver).TransformAsync(principal);

        Assert.Equal(0, resolver.CallCount);
        Assert.False(transformed.Identity?.IsAuthenticated);
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == IdentityClaimTypes.Permission);
    }

    [Fact]
    public async Task Issuer_provider_key_is_stable_and_namespaced()
    {
        var first = OidcLoginProvider.FromIssuer("https://identity.example.test/");
        var second = OidcLoginProvider.FromIssuer("https://identity.example.test/");
        var otherIssuer = OidcLoginProvider.FromIssuer("https://other.example.test/");

        Assert.Equal(first, second);
        Assert.NotEqual(first, otherIssuer);
        Assert.StartsWith("oidc:", first);
        Assert.True(first.Length <= 128);
    }

    private static ClaimsPrincipal CreatePrincipal(params Claim[] additionalClaims) =>
        new(new ClaimsIdentity(
            [new Claim("iss", "https://identity.example.test/"),
             new Claim("sub", "stable-subject"), .. additionalClaims],
            authenticationType: "Bearer"));

    private static LocalIdentityClaimsTransformation CreateTransformation(ILocalIdentityResolver? resolver) =>
        new(resolver ?? new DenyAllLocalIdentityResolver());

    private sealed class FakeResolver(LocalIdentitySnapshot? snapshot) : ILocalIdentityResolver
    {
        public int CallCount { get; private set; }

        public Task<LocalIdentitySnapshot?> ResolveAsync(
            string issuer,
            string subject,
            CancellationToken cancellationToken = default)
        {
            CallCount++;
            return Task.FromResult(snapshot);
        }
    }
}
