namespace SocialInsurance.Platform.Infrastructure.Identity;

public interface IIdentityAuditWriter
{
    Task AppendAsync(
        Guid? actorUserId,
        string action,
        string targetType,
        string targetId,
        IReadOnlyDictionary<string, string?> changes,
        CancellationToken cancellationToken = default);
}
