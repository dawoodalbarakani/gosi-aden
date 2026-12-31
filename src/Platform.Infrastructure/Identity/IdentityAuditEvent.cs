namespace SocialInsurance.Platform.Infrastructure.Identity;

public sealed class IdentityAuditEvent
{
    public Guid Id { get; set; }
    public Guid? ActorUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
    public string? CorrelationId { get; set; }
    public string? ChangeSummaryJson { get; set; }

    public ApplicationUser? Actor { get; set; }
}
