using SocialInsurance.Platform.Abstractions.Employment;

namespace SocialInsurance.Platform.Application.Employment;

public sealed class EmploymentReviewService(IEmploymentReviewStore store)
{
    public Task<EmploymentReviewPage> ListPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 100);
        return store.ListPendingAsync(safePage, safePageSize, cancellationToken);
    }

    public Task<IReadOnlyList<EmploymentLifecycleEventSummary>> ListEventsAsync(
        Guid employmentId, int limit, CancellationToken cancellationToken = default)
    {
        if (employmentId == Guid.Empty) throw new ArgumentException("Employment id is required.", nameof(employmentId));
        return store.ListEventsAsync(employmentId, Math.Clamp(limit, 1, 200), cancellationToken);
    }
}
