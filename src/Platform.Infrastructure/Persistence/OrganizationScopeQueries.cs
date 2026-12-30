using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;

namespace SocialInsurance.Platform.Infrastructure.Persistence;

internal static class OrganizationScopeQueries
{
    public static IQueryable<EmploymentRelationshipRecord> WithinOrganizationScope(
        this IQueryable<EmploymentRelationshipRecord> query,
        PlatformDbContext context,
        IReadOnlyCollection<Guid> scopeIds)
    {
        if (scopeIds.Count == 0)
            return query.Where(_ => false);

        return query.Where(record =>
            record.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.OrganizationUnitId.Value &&
                scopeIds.Contains(closure.AncestorId)) &&
            record.InsuredPerson.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.InsuredPerson.OrganizationUnitId.Value &&
                scopeIds.Contains(closure.AncestorId)) &&
            record.Employer.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.Employer.OrganizationUnitId.Value &&
                scopeIds.Contains(closure.AncestorId)));
    }


    public static IQueryable<EmployerRecord> WithinOrganizationScope(
        this IQueryable<EmployerRecord> query, PlatformDbContext context, IReadOnlyCollection<Guid> scopeIds)
    {
        if (scopeIds.Count == 0) return query.Where(_ => false);
        return query.Where(record => record.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.OrganizationUnitId.Value &&
                scopeIds.Contains(closure.AncestorId)));
    }

    public static IQueryable<InsuredPersonRecord> WithinOrganizationScope(
        this IQueryable<InsuredPersonRecord> query, PlatformDbContext context, IReadOnlyCollection<Guid> scopeIds)
    {
        if (scopeIds.Count == 0) return query.Where(_ => false);
        return query.Where(record => record.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.OrganizationUnitId.Value &&
                scopeIds.Contains(closure.AncestorId)));
    }

    public static Task<bool> CanAccessUnitAsync(
        this PlatformDbContext context,
        Guid unitId,
        IReadOnlyCollection<Guid> scopeIds,
        CancellationToken cancellationToken)
    {
        if (scopeIds.Count == 0)
            return Task.FromResult(false);

        return context.OrganizationUnitClosures.AsNoTracking().AnyAsync(
            closure => closure.DescendantId == unitId && scopeIds.Contains(closure.AncestorId),
            cancellationToken);
    }
}
