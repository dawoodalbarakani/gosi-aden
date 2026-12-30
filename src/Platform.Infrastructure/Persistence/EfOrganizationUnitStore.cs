using Microsoft.EntityFrameworkCore;
using Npgsql;
using SocialInsurance.Platform.Abstractions.Organization;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using SocialInsurance.Platform.Infrastructure.Authorization;

namespace SocialInsurance.Platform.Infrastructure.Persistence;

public sealed class EfOrganizationUnitStore(PlatformDbContext context,IOrganizationScopeAccessor scopes) : IOrganizationUnitStore
{
    public async Task<IReadOnlyList<OrganizationUnitSummary>> ListAsync(CancellationToken cancellationToken = default) =>
        await context.OrganizationUnits.AsNoTracking().WithinOrganizationScope(context,scopes.Grants)
            .OrderBy(x => x.ParentId).ThenBy(x => x.UnitTypeCode).ThenBy(x => x.Code)
            .Select(x => new OrganizationUnitSummary(
                x.Id, x.Code, x.Name, x.UnitTypeCode, x.ParentId, x.Status,
                x.EffectiveFrom, x.EffectiveTo, x.Version))
            .ToListAsync(cancellationToken);

    public async Task<OrganizationUnitSummary?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.OrganizationUnits.AsNoTracking().WithinOrganizationScope(context,scopes.Grants)
            .Where(x => x.Id == id)
            .Select(x => new OrganizationUnitSummary(
                x.Id, x.Code, x.Name, x.UnitTypeCode, x.ParentId, x.Status,
                x.EffectiveFrom, x.EffectiveTo, x.Version))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<OrganizationUnitSummary> CreateAsync(
        OrganizationUnitDraft draft, CancellationToken cancellationToken = default)
    {
        if (draft.ParentId == Guid.Empty)
            throw new InvalidOperationException("Parent organization unit identifier is invalid.");
        if (draft.ParentId is not null &&
            !await context.OrganizationUnits.AnyAsync(
                x => x.Id == draft.ParentId && x.Status == "active", cancellationToken))
            throw new InvalidOperationException("Parent organization unit does not exist or is not active.");

        var now = DateTimeOffset.UtcNow;
        var unit = new OrganizationUnitRecord
        {
            Id = Guid.NewGuid(), Code = draft.Code, Name = draft.Name,
            UnitTypeCode = draft.UnitTypeCode, ParentId = draft.ParentId,
            Status = "active", EffectiveFrom = draft.EffectiveFrom,
            EffectiveTo = draft.EffectiveTo, Version = 1, CreatedAt = now, UpdatedAt = now
        };
        context.OrganizationUnits.Add(unit);
        context.OrganizationUnitClosures.Add(new OrganizationUnitClosureRecord
        {
            AncestorId = unit.Id, DescendantId = unit.Id, Depth = 0
        });
        if (draft.ParentId is Guid parentId)
        {
            var ancestors = await context.OrganizationUnitClosures.AsNoTracking()
                .Where(x => x.DescendantId == parentId).ToListAsync(cancellationToken);
            context.OrganizationUnitClosures.AddRange(ancestors.Select(x => new OrganizationUnitClosureRecord
            {
                AncestorId = x.AncestorId, DescendantId = unit.Id, Depth = x.Depth + 1
            }));
        }

        try { await context.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException pg && pg.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new InvalidOperationException("An organization unit with this code already exists at the same parent level.");
        }

        return new(unit.Id, unit.Code, unit.Name, unit.UnitTypeCode, unit.ParentId,
            unit.Status, unit.EffectiveFrom, unit.EffectiveTo, unit.Version);
    }
}
