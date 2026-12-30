namespace SocialInsurance.Platform.Infrastructure.Persistence.Entities;

public sealed class EmploymentLifecycleEventRecord
{
    public Guid Id { get; set; }
    public Guid EmploymentRelationshipId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public DateOnly? EndDate { get; set; }
    public Guid ActorUserId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string? ReasonCode { get; set; }
    public string? Notes { get; set; }
    public string? CorrelationId { get; set; }
    public int ResultingVersion { get; set; }
}
