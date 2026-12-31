using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace SocialInsurance.Platform.Infrastructure.Identity;

public sealed class EfIdentityAuditWriter(
    IdentityPlatformDbContext dbContext,
    IHttpContextAccessor httpContextAccessor,
    TimeProvider timeProvider) : IIdentityAuditWriter
{
    public async Task AppendAsync(
        Guid? actorUserId,
        string action,
        string targetType,
        string targetId,
        IReadOnlyDictionary<string, string?> changes,
        CancellationToken cancellationToken = default)
    {
        ValidateRequired(action, nameof(action));
        ValidateRequired(targetType, nameof(targetType));
        ValidateRequired(targetId, nameof(targetId));

        var correlationId = httpContextAccessor.HttpContext?.TraceIdentifier ?? Activity.Current?.TraceId.ToString();
        if (correlationId?.Length > 128)
        {
            correlationId = correlationId[..128];
        }

        dbContext.AuditEvents.Add(new IdentityAuditEvent
        {
            Id = Guid.NewGuid(),
            ActorUserId = actorUserId,
            Action = action,
            TargetType = targetType,
            TargetId = targetId,
            OccurredAt = timeProvider.GetUtcNow(),
            CorrelationId = correlationId,
            ChangeSummaryJson = IdentityAuditSummary.Serialize(changes)
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateRequired(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        if (value.Length > 128)
        {
            throw new ArgumentException("Audit identifier must not exceed 128 characters.", parameterName);
        }
    }
}
