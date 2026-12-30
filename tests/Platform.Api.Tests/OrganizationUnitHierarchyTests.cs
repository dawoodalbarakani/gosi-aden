using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Persistence;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using Xunit;

namespace Platform.Api.Tests;

public sealed class OrganizationUnitHierarchyTests
{
    [Fact]
    public async Task Creating_a_child_persists_self_and_ancestor_closure_rows()
    {
        var options = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options;
        await using var context = new PlatformDbContext(options);
        var rootId = Guid.NewGuid();
        context.OrganizationUnits.Add(new OrganizationUnitRecord
        {
            Id = rootId, Code = "HQ", Name = "Head office", UnitTypeCode = "HEAD_OFFICE",
            Status = "active", EffectiveFrom = new DateOnly(2026, 1, 1),
            CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow
        });
        context.OrganizationUnitClosures.Add(new OrganizationUnitClosureRecord
        {
            AncestorId = rootId, DescendantId = rootId, Depth = 0
        });
        await context.SaveChangesAsync();
        var store = new EfOrganizationUnitStore(context, new FixedScopeAccessor(rootId));
        var child = await store.CreateAsync(new(
            "BR-01", "Branch 01", "BRANCH", rootId, new DateOnly(2026, 1, 1), null));
        var closure = await context.OrganizationUnitClosures.AsNoTracking()
            .Where(x => x.DescendantId == child.Id).OrderBy(x => x.Depth).ToListAsync();
        Assert.Collection(closure,
            self => { Assert.Equal(child.Id, self.AncestorId); Assert.Equal(0, self.Depth); },
            root => { Assert.Equal(rootId, root.AncestorId); Assert.Equal(1, root.Depth); });
    }

    [Fact]
    public async Task Creating_a_child_under_missing_parent_is_rejected()
    {
        var options = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options;
        await using var context = new PlatformDbContext(options);
        var store = new EfOrganizationUnitStore(context, new FixedScopeAccessor(Guid.NewGuid()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.CreateAsync(new(
            "BR-02", "Branch 02", "BRANCH", Guid.NewGuid(), new DateOnly(2026, 1, 1), null)));
    }
    private sealed class FixedScopeAccessor(Guid id) : SocialInsurance.Platform.Infrastructure.Authorization.IOrganizationScopeAccessor
    {
        public IReadOnlyCollection<SocialInsurance.Platform.Infrastructure.Authorization.OrganizationScopeGrant> Grants =>
            [new("HEAD_OFFICE", id)];
    }
}
