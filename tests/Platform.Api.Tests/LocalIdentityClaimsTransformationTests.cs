using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using SocialInsurance.Platform.Api.Authentication;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Infrastructure.Identity;
using Xunit;

namespace Platform.Api.Tests;

public sealed class LocalIdentityClaimsTransformationTests
{
    [Fact]
    public async Task Transformation_removes_external_permissions_when_no_local_mapping_exists()
    {
        var principal = CreatePrincipal(
            new Claim(PermissionClaims.Permission, "system.admin"));

        var transformed = await CreateTransformation(null).TransformAsync(principal);

        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == PermissionClaims.Permission);
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == LocalIdentityClaimsTransformation.LocalUserIdClaim);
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
            new Claim(PermissionClaims.Permission, "system.admin"));

        var transformed = await CreateTransformation(resolver).TransformAsync(principal);

        Assert.DoesNotContain(transformed.Claims, claim =>
            claim.Type == PermissionClaims.Permission && claim.Value == "system.admin");
        Assert.Contains(transformed.Claims, claim =>
            claim.Type == PermissionClaims.Permission && claim.Value == "contributions.read");
        Assert.Single(transformed.Claims.Where(claim =>
            claim.Type == PermissionClaims.Permission && claim.Value == "contributions.read"));
        Assert.Contains(transformed.Claims, claim =>
            claim.Type == LocalIdentityClaimsTransformation.LocalUserIdClaim &&
            claim.Value == userId.ToString("D"));
        Assert.Contains(transformed.Claims, claim =>
            claim.Type == LocalIdentityClaimsTransformation.OrganizationScopeClaim &&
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
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == PermissionClaims.Permission);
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

    private static ClaimsPrincipal CreatePrincipal(params Claim[] additionalClaims)
    {
        return new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("iss", "https://identity.example.test/"),
             new Claim("sub", "stable-subject") , .. additionalClaims],
            authenticationType: "Bearer"));
    }

    private static LocalIdentityClaimsTransformation CreateTransformation(ILocalIdentityResolver? resolver)
    {
        var services = new ServiceCollection();
        if (resolver is not null)
        {
            services.AddSingleton(resolver);
        }

        return new LocalIdentityClaimsTransformation(services.BuildServiceProvider());
    }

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
