using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using SocialInsurance.Platform.Infrastructure.Authorization;
using Xunit;

namespace Platform.Api.Tests;

public sealed class OrganizationScopeAuthorizationTests
{
    [Fact]
    public async Task Matching_local_scope_is_authorized()
    {
        var scopeId = Guid.NewGuid();
        var principal = CreatePrincipal(
            new Claim(IdentityClaimTypes.LocalUserId, Guid.NewGuid().ToString("D")),
            new Claim(IdentityClaimTypes.OrganizationScope, $"branch:{scopeId:D}"));

        var result = await Authorize(principal, "branch", scopeId);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Missing_scope_is_denied()
    {
        var principal = CreatePrincipal(
            new Claim(IdentityClaimTypes.LocalUserId, Guid.NewGuid().ToString("D")));

        var result = await Authorize(principal, "branch", Guid.NewGuid());

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Scope_of_another_type_or_identifier_is_denied()
    {
        var grantedId = Guid.NewGuid();
        var principal = CreatePrincipal(
            new Claim(IdentityClaimTypes.LocalUserId, Guid.NewGuid().ToString("D")),
            new Claim(IdentityClaimTypes.OrganizationScope, $"department:{grantedId:D}"));

        var result = await Authorize(principal, "branch", grantedId);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Scope_policy_rejects_malformed_identifiers()
    {
        var provider = new PermissionPolicyProvider(Options.Create(new AuthorizationOptions()));

        Assert.Null(await provider.GetPolicyAsync("OrganizationScope:branch:not-a-guid"));
        Assert.Null(await provider.GetPolicyAsync("OrganizationScope::" + Guid.NewGuid()));
    }

    private static ClaimsPrincipal CreatePrincipal(params Claim[] claims) =>
        new(new ClaimsIdentity(claims, "Bearer"));

    private static async Task<AuthorizationResult> Authorize(
        ClaimsPrincipal principal,
        string scopeType,
        Guid scopeId)
    {
        var context = new AuthorizationHandlerContext(
            [new OrganizationScopeRequirement(scopeType, scopeId)],
            principal,
            resource: null);
        await new OrganizationScopeAuthorizationHandler().HandleAsync(context);
        return context.HasSucceeded
            ? AuthorizationResult.Success()
            : AuthorizationResult.Failed();
    }
}
