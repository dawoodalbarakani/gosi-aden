namespace SocialInsurance.Platform.Abstractions.Employment;

public sealed record EmploymentReviewItem(
    Guid Id, string PersonNumber, string InsuredPersonName,
    string EmployerNumber, string EmployerName, DateOnly StartDate,
    DateOnly? EndDate, DateTimeOffset SubmittedAt, int Version, Guid? CreatedByUserId);

public sealed record EmploymentReviewPage(
    IReadOnlyList<EmploymentReviewItem> Items, int Page, int PageSize, int TotalCount);

public sealed record EmploymentLifecycleEventSummary(
    Guid Id, Guid EmploymentRelationshipId, string Action, string PreviousStatus,
    string NewStatus, DateOnly? EndDate, Guid ActorUserId, DateTimeOffset OccurredAt,
    string? ReasonCode, string? Notes, string? CorrelationId, int ResultingVersion);

public interface IEmploymentReviewStore
{
    Task<EmploymentReviewPage> ListPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmploymentLifecycleEventSummary>> ListEventsAsync(Guid employmentId, int limit, CancellationToken cancellationToken = default);
}
