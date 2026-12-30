using SocialInsurance.Platform.Abstractions.Employment;

namespace SocialInsurance.Platform.Api.Contracts;

public sealed record EmploymentReviewQueueResponse(
    IReadOnlyList<EmploymentReviewItem> Items, int Page, int PageSize, int TotalCount);

public sealed record EmploymentLifecycleHistoryResponse(
    IReadOnlyList<EmploymentLifecycleEventSummary> Items);
