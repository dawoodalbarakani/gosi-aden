using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Options;
using SocialInsurance.Platform.Infrastructure.Authorization;
using Xunit;

namespace Platform.Api.Tests;

public sealed class PermissionAuthorizationTests
{
    [Fact]
    public async Task Handler_grants_permission_when_validated_principal_has_exact_claim()
    {
        var identity = new ClaimsIdentity(
            [new Claim(PermissionClaims.Permission, "institution.profile.read")],
            authenticationType: "test");
        var context = new AuthorizationHandlerContext(
            [new PermissionRequirement("institution.profile.read")],
            new ClaimsPrincipal(identity),
            resource: null);

        await new PermissionAuthorizationHandler().HandleAsync(context);

        Assert.True(context.HasSucceeded);
    }

    [Fact]
    public async Task Handler_does_not_grant_a_different_permission()
    {
        var identity = new ClaimsIdentity(
            [new Claim(PermissionClaims.Permission, "institution.profile.read")],
            authenticationType: "test");
        var context = new AuthorizationHandlerContext(
            [new PermissionRequirement("institution.profile.update")],
            new ClaimsPrincipal(identity),
            resource: null);

        await new PermissionAuthorizationHandler().HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task Handler_does_not_grant_permission_to_anonymous_principal()
    {
        var identity = new ClaimsIdentity(
            [new Claim(PermissionClaims.Permission, "institution.profile.read")]);
        var context = new AuthorizationHandlerContext(
            [new PermissionRequirement("institution.profile.read")],
            new ClaimsPrincipal(identity),
            resource: null);

        await new PermissionAuthorizationHandler().HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task Policy_provider_builds_authenticated_permission_policy()
    {
        var provider = new PermissionPolicyProvider(Options.Create(new AuthorizationOptions()));

        var policy = await provider.GetPolicyAsync("Permission:institution.profile.read");

        Assert.NotNull(policy);
        Assert.Contains(policy!.Requirements, requirement => requirement is DenyAnonymousAuthorizationRequirement);
        Assert.Contains(policy.Requirements, requirement =>
            requirement is PermissionRequirement permission &&
            permission.Permission == "institution.profile.read");
    }

    [Fact]
    public async Task Policy_provider_rejects_empty_permission_key()
    {
        var provider = new PermissionPolicyProvider(Options.Create(new AuthorizationOptions()));

        var policy = await provider.GetPolicyAsync("Permission: ");

        Assert.Null(policy);
    }
}
