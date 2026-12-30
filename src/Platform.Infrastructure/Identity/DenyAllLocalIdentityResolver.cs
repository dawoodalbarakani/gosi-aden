namespace SocialInsurance.Platform.Infrastructure.Identity;

/// <summary>Fail-closed resolver used when an installation has no Identity store configured.</summary>
public sealed class DenyAllLocalIdentityResolver : ILocalIdentityResolver
{
    public Task<LocalIdentitySnapshot?> ResolveAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<LocalIdentitySnapshot?>(null);
}
