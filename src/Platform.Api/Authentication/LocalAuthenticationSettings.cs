namespace SocialInsurance.Platform.Api.Authentication;

public sealed record LocalAuthenticationSettings(
    string Issuer,
    string Audience,
    byte[] SigningKey)
{
    public TimeSpan AccessTokenLifetime { get; } = TimeSpan.FromMinutes(10);
    public TimeSpan RefreshTokenLifetime { get; } = TimeSpan.FromDays(14);
}
