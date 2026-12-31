using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Infrastructure.Authorization;

namespace SocialInsurance.Platform.Infrastructure.Persistence;

public sealed class EfEmploymentReviewStore(PlatformDbContext context,IOrganizationScopeAccessor scopes) : IEmploymentReviewStore
{
    public async Task<EmploymentReviewPage> ListPendingAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var visibleIds = await context.EmploymentRelationships.AsNoTracking()
            .WithinOrganizationScope(context, scopes.Grants)
            .Select(x => x.Id)
            .ToArrayAsync(cancellationToken);
        if (visibleIds.Length == 0)
            return new EmploymentReviewPage(Array.Empty<EmploymentReviewItem>(), page, pageSize, 0);

        var query = context.EmploymentRelationships.AsNoTracking()
            .Where(x => visibleIds.Contains(x.Id) && x.CoverageStatus == "pending_review");
        var total = await query.CountAsync(cancellationToken);
        var rows = await query.Include(x => x.InsuredPerson).Include(x => x.Employer)
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var items = rows.Select(x => new EmploymentReviewItem(
            x.Id, x.InsuredPerson.PersonNumber,
            $"{x.InsuredPerson.GivenName} {x.InsuredPerson.FamilyName}",
            x.Employer.EmployerNumber, x.Employer.LegalName,
            x.StartDate, x.EndDate, x.CreatedAt, x.Version, x.CreatedByUserId)).ToArray();
        return new EmploymentReviewPage(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<EmploymentLifecycleEventSummary>> ListEventsAsync(
        Guid employmentId, int limit, CancellationToken cancellationToken = default)
    {
        var isVisible = await context.EmploymentRelationships.AsNoTracking()
            .WithinOrganizationScope(context,scopes.Grants)
            .AnyAsync(x => x.Id == employmentId, cancellationToken);
        if (!isVisible) return Array.Empty<EmploymentLifecycleEventSummary>();

        return await context.EmploymentLifecycleEvents.AsNoTracking()
            .Where(x => x.EmploymentRelationshipId == employmentId)
            .OrderByDescending(x => x.ResultingVersion)
            .Take(limit)
            .Select(x => new EmploymentLifecycleEventSummary(
                x.Id, x.EmploymentRelationshipId, x.Action, x.PreviousStatus,
                x.NewStatus, x.EndDate, x.ActorUserId, x.OccurredAt,
                x.ReasonCode, x.Notes, x.CorrelationId, x.ResultingVersion))
            .ToListAsync(cancellationToken);
    }
}
