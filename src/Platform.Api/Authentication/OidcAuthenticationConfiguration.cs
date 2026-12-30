using Microsoft.Extensions.Configuration;

namespace SocialInsurance.Platform.Api.Authentication;

public static class OidcAuthenticationConfiguration
{
    public static IReadOnlyList<string> Validate(IConfiguration configuration, bool isDevelopment)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var authority = configuration["Authentication:Authority"]?.Trim();
        var audience = configuration["Authentication:Audience"]?.Trim();
        var hasAuthority = !string.IsNullOrWhiteSpace(authority);
        var hasAudience = !string.IsNullOrWhiteSpace(audience);
        var errors = new List<string>();

        if (!hasAuthority && !hasAudience && isDevelopment)
        {
            return errors;
        }

        if (!hasAuthority)
        {
            errors.Add("Authentication:Authority must be configured for OIDC authentication.");
        }

        if (!hasAudience)
        {
            errors.Add("Authentication:Audience must be configured for OIDC authentication.");
        }

        if (hasAuthority)
        {
            if (!Uri.TryCreate(authority, UriKind.Absolute, out var authorityUri))
            {
                errors.Add("Authentication:Authority must be an absolute URI.");
            }
            else if (!isDevelopment && !string.Equals(authorityUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add("Authentication:Authority must use HTTPS outside the Development environment.");
            }
        }

        return errors;
    }
}
