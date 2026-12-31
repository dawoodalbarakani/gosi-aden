using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Application.Employment;
using Xunit;

namespace Platform.Api.Tests;

public sealed class EmploymentReviewServiceTests
{
    [Fact]
    public async Task Clamps_queue_pagination_to_safe_bounds()
    {
        var store = new FakeStore();
        var result = await new EmploymentReviewService(store).ListPendingAsync(0, 500);
        Assert.Equal(1, store.Page);
        Assert.Equal(100, store.PageSize);
        Assert.Equal(1, result.Page);
        Assert.Equal(100, result.PageSize);
    }

    [Fact]
    public async Task Clamps_history_limit()
    {
        var store = new FakeStore();
        await new EmploymentReviewService(store).ListEventsAsync(Guid.NewGuid(), 500);
        Assert.Equal(200, store.Limit);
    }

    [Fact]
    public async Task Rejects_empty_employment_id_for_history()
    {
        var service = new EmploymentReviewService(new FakeStore());
        await Assert.ThrowsAsync<ArgumentException>(() => service.ListEventsAsync(Guid.Empty, 10));
    }

    private sealed class FakeStore : IEmploymentReviewStore
    {
        public int Page { get; private set; }
        public int PageSize { get; private set; }
        public int Limit { get; private set; }

        public Task<EmploymentReviewPage> ListPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            Page = page;
            PageSize = pageSize;
            return Task.FromResult(new EmploymentReviewPage([], page, pageSize, 0));
        }

        public Task<IReadOnlyList<EmploymentLifecycleEventSummary>> ListEventsAsync(Guid employmentId, int limit, CancellationToken cancellationToken = default)
        {
            Limit = limit;
            return Task.FromResult<IReadOnlyList<EmploymentLifecycleEventSummary>>([]);
        }
    }
}
