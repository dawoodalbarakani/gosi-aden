using System.Security.Cryptography;
using System.Text;

namespace SocialInsurance.Platform.Infrastructure.Identity;

/// <summary>
/// Namespaces local GOSI credentials separately from external OIDC login providers.
/// </summary>
public static class LocalLoginProvider
{
    public static string FromIssuer(string issuer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(issuer));
        return "local:" + Convert.ToHexString(digest).ToLowerInvariant();
    }
}
