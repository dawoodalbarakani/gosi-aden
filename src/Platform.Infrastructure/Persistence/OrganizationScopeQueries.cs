using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;

namespace SocialInsurance.Platform.Infrastructure.Persistence;

internal static class OrganizationScopeQueries
{
    private static IQueryable<Guid> ValidScopeIds(
        PlatformDbContext context,
        IReadOnlyCollection<OrganizationScopeGrant> grants)
    {
        IQueryable<Guid>? validIds = null;
        foreach (var grant in grants)
        {
            var matchingUnit = context.OrganizationUnits.AsNoTracking()
                .Where(unit => unit.Id == grant.ScopeId && unit.UnitTypeCode == grant.ScopeType)
                .Select(unit => unit.Id);
            validIds = validIds is null ? matchingUnit : validIds.Concat(matchingUnit);
        }

        return validIds ?? context.OrganizationUnits.Where(_ => false).Select(unit => unit.Id);
    }

    public static IQueryable<OrganizationUnitRecord> WithinOrganizationScope(
        this IQueryable<OrganizationUnitRecord> query,
        PlatformDbContext context,
        IReadOnlyCollection<OrganizationScopeGrant> grants)
    {
        var validScopeIds = ValidScopeIds(context, grants);
        return query.Where(unit => context.OrganizationUnitClosures.Any(closure =>
            closure.DescendantId == unit.Id && validScopeIds.Contains(closure.AncestorId)));
    }

    public static IQueryable<EmploymentRelationshipRecord> WithinOrganizationScope(
        this IQueryable<EmploymentRelationshipRecord> query,
        PlatformDbContext context,
        IReadOnlyCollection<OrganizationScopeGrant> grants)
    {
        var validScopeIds = ValidScopeIds(context, grants);
        return query.Where(record =>
            record.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.OrganizationUnitId.Value &&
                validScopeIds.Contains(closure.AncestorId)) &&
            record.InsuredPerson.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.InsuredPerson.OrganizationUnitId.Value &&
                validScopeIds.Contains(closure.AncestorId)) &&
            record.Employer.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.Employer.OrganizationUnitId.Value &&
                validScopeIds.Contains(closure.AncestorId)));
    }

    public static IQueryable<EmployerRecord> WithinOrganizationScope(
        this IQueryable<EmployerRecord> query,
        PlatformDbContext context,
        IReadOnlyCollection<OrganizationScopeGrant> grants)
    {
        var validScopeIds = ValidScopeIds(context, grants);
        return query.Where(record => record.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.OrganizationUnitId.Value &&
                validScopeIds.Contains(closure.AncestorId)));
    }

    public static IQueryable<InsuredPersonRecord> WithinOrganizationScope(
        this IQueryable<InsuredPersonRecord> query,
        PlatformDbContext context,
        IReadOnlyCollection<OrganizationScopeGrant> grants)
    {
        var validScopeIds = ValidScopeIds(context, grants);
        return query.Where(record => record.OrganizationUnitId.HasValue &&
            context.OrganizationUnitClosures.Any(closure =>
                closure.DescendantId == record.OrganizationUnitId.Value &&
                validScopeIds.Contains(closure.AncestorId)));
    }

    public static Task<bool> CanAccessUnitAsync(
        this PlatformDbContext context,
        Guid unitId,
        IReadOnlyCollection<OrganizationScopeGrant> grants,
        CancellationToken cancellationToken)
    {
        var validScopeIds = ValidScopeIds(context, grants);
        return context.OrganizationUnitClosures.AsNoTracking().AnyAsync(
            closure => closure.DescendantId == unitId && validScopeIds.Contains(closure.AncestorId),
            cancellationToken);
    }
}
