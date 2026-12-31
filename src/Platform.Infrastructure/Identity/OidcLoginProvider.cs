using System.Security.Cryptography;
using System.Text;

namespace SocialInsurance.Platform.Infrastructure.Identity;

/// <summary>
/// Produces a stable, issuer-namespaced ASP.NET Identity login provider key.
/// The issuer itself is not stored in Identity's 128-character provider-name column.
/// </summary>
public static class OidcLoginProvider
{
    public static string FromIssuer(string issuer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(issuer));
        return "oidc:" + Convert.ToHexString(digest).ToLowerInvariant();
    }
}
