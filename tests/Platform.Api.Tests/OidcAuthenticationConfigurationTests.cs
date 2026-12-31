using Microsoft.Extensions.Configuration;
using SocialInsurance.Platform.Api.Authentication;
using Xunit;

namespace Platform.Api.Tests;

public sealed class OidcAuthenticationConfigurationTests
{
    [Fact]
    public void Production_requires_authority_and_audience()
    {
        var configuration = new ConfigurationBuilder().Build();

        var errors = OidcAuthenticationConfiguration.Validate(configuration, isDevelopment: false);

        Assert.Contains(errors, error => error.Contains("Authentication:Authority", StringComparison.Ordinal));
        Assert.Contains(errors, error => error.Contains("Authentication:Audience", StringComparison.Ordinal));
    }

    [Fact]
    public void Production_rejects_non_https_authority()
    {
        var configuration = CreateConfiguration(
            authority: "http://identity.example.test",
            audience: "social-insurance-api");

        var errors = OidcAuthenticationConfiguration.Validate(configuration, isDevelopment: false);

        Assert.Contains(errors, error => error.Contains("HTTPS", StringComparison.Ordinal));
    }

    [Fact]
    public void Production_accepts_https_authority_and_non_empty_audience()
    {
        var configuration = CreateConfiguration(
            authority: "https://identity.example.test",
            audience: "social-insurance-api");

        var errors = OidcAuthenticationConfiguration.Validate(configuration, isDevelopment: false);

        Assert.Empty(errors);
    }

    [Fact]
    public void Development_allows_unconfigured_oidc_for_local_health_and_api_tests()
    {
        var configuration = new ConfigurationBuilder().Build();

        var errors = OidcAuthenticationConfiguration.Validate(configuration, isDevelopment: true);

        Assert.Empty(errors);
    }

    [Fact]
    public void Development_rejects_partial_oidc_configuration()
    {
        var configuration = CreateConfiguration(
            authority: "https://identity.example.test",
            audience: null);

        var errors = OidcAuthenticationConfiguration.Validate(configuration, isDevelopment: true);

        Assert.Contains(errors, error => error.Contains("Authentication:Audience", StringComparison.Ordinal));
    }

    [Fact]
    public void Rejects_malformed_authority()
    {
        var configuration = CreateConfiguration(
            authority: "not-a-uri",
            audience: "social-insurance-api");

        var errors = OidcAuthenticationConfiguration.Validate(configuration, isDevelopment: true);

        Assert.Contains(errors, error => error.Contains("absolute URI", StringComparison.Ordinal));
    }

    private static IConfiguration CreateConfiguration(string? authority, string? audience)
    {
        var values = new Dictionary<string, string?>();
        if (authority is not null)
        {
            values["Authentication:Authority"] = authority;
        }

        if (audience is not null)
        {
            values["Authentication:Audience"] = audience;
        }

        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }
}
