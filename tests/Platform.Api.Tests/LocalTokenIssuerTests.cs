using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using SocialInsurance.Platform.Api.Authentication;
using SocialInsurance.Platform.Infrastructure.Identity;
using Xunit;

namespace Platform.Api.Tests;

public sealed class LocalTokenIssuerTests
{
    [Fact]
    public void Creates_short_lived_token_for_the_local_GOSI_issuer_and_audience()
    {
        var settings = new LocalAuthenticationSettings(
            "https://gcss.momken.com",
            "gosi-api",
            RandomNumberGenerator.GetBytes(64));
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "administrator",
            DisplayName = "GOSI Administrator",
            Email = "admin@example.test"
        };

        var result = new LocalTokenIssuer(settings, TimeProvider.System).Create(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Token);

        Assert.Equal(settings.Issuer, token.Issuer);
        Assert.Equal(settings.Audience, Assert.Single(token.Audiences));
        Assert.Equal(user.Id.ToString("D"), token.Subject);
        Assert.Equal("GOSI Administrator", token.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.Name).Value);
        Assert.InRange(result.ExpiresAt - DateTimeOffset.UtcNow, TimeSpan.FromMinutes(9), TimeSpan.FromMinutes(10));
    }
}
