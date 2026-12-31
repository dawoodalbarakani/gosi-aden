using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Infrastructure.Persistence;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using SocialInsurance.Platform.Infrastructure.Authorization;
using Xunit;

namespace Platform.Api.Tests;

public sealed class EmploymentAuditApprovalPostgreSqlTests
{
    [Fact]
    public async Task Registration_and_approval_write_actor_attributed_append_only_events()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Platform");
        Assert.False(string.IsNullOrWhiteSpace(connectionString),
            "The PostgreSQL CI service must provide ConnectionStrings__Platform.");

        var options = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        await using var context = new PlatformDbContext(options);
        await context.Database.MigrateAsync();

        var creatorId = Guid.NewGuid();
        var approverId = Guid.NewGuid();
        var personId = Guid.NewGuid();
        var otherPersonId = Guid.NewGuid();
        var rootId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var otherBranchId = Guid.NewGuid();
        var otherEmploymentId = Guid.NewGuid();
        var employerId = Guid.NewGuid();
        var otherEmployerId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        context.OrganizationUnits.AddRange(
            new OrganizationUnitRecord { Id = rootId, Code = "HQ", Name = "Head office", UnitTypeCode = "HEAD_OFFICE", Status = "active", EffectiveFrom = new DateOnly(2020, 1, 1), CreatedAt = now, UpdatedAt = now },
            new OrganizationUnitRecord { Id = branchId, Code = "BR-A", Name = "Branch A", UnitTypeCode = "BRANCH", ParentId = rootId, Status = "active", EffectiveFrom = new DateOnly(2020, 1, 1), CreatedAt = now, UpdatedAt = now },
            new OrganizationUnitRecord { Id = otherBranchId, Code = "BR-B", Name = "Branch B", UnitTypeCode = "BRANCH", ParentId = rootId, Status = "active", EffectiveFrom = new DateOnly(2020, 1, 1), CreatedAt = now, UpdatedAt = now });
        context.OrganizationUnitClosures.AddRange(
            new OrganizationUnitClosureRecord { AncestorId = rootId, DescendantId = rootId, Depth = 0 },
            new OrganizationUnitClosureRecord { AncestorId = branchId, DescendantId = branchId, Depth = 0 },
            new OrganizationUnitClosureRecord { AncestorId = otherBranchId, DescendantId = otherBranchId, Depth = 0 },
            new OrganizationUnitClosureRecord { AncestorId = rootId, DescendantId = branchId, Depth = 1 },
            new OrganizationUnitClosureRecord { AncestorId = rootId, DescendantId = otherBranchId, Depth = 1 });
        context.InsuredPeople.Add(new InsuredPersonRecord
        {
            Id = personId,
            OrganizationUnitId = branchId,
            PersonNumber = $"AUDI-I-{Guid.NewGuid():N}",
            GivenName = "Synthetic",
            FamilyName = "Insured",
            CountryCode = "ZZ",
            JurisdictionCode = "TEST",
            Status = "pending_review",
            CreatedAt = now,
            UpdatedAt = now
        });
        context.Employers.Add(new EmployerRecord
        {
            Id = employerId,
            OrganizationUnitId = branchId,
            EmployerNumber = $"AUDI-E-{Guid.NewGuid():N}",
            LegalName = "Synthetic Audit Employer",
            EntityTypeCode = "COMPANY",
            CountryCode = "ZZ",
            JurisdictionCode = "TEST",
            Status = "active",
            CreatedAt = now,
            UpdatedAt = now
        });
        context.InsuredPeople.Add(new InsuredPersonRecord
        {
            Id = otherPersonId, OrganizationUnitId = otherBranchId,
            PersonNumber = $"AUDI-I-{Guid.NewGuid():N}", GivenName = "Other",
            FamilyName = "Branch", CountryCode = "ZZ", JurisdictionCode = "TEST",
            Status = "pending_review", CreatedAt = now, UpdatedAt = now
        });
        context.Employers.Add(new EmployerRecord
        {
            Id = otherEmployerId, OrganizationUnitId = otherBranchId,
            EmployerNumber = $"AUDI-E-{Guid.NewGuid():N}", LegalName = "Other Branch Employer",
            EntityTypeCode = "COMPANY", CountryCode = "ZZ", JurisdictionCode = "TEST",
            Status = "active", CreatedAt = now, UpdatedAt = now
        });
        await context.SaveChangesAsync();

        var scope = new FixedOrganizationScopeAccessor(branchId);
        var registry = new EfEmploymentRegistryStore(context, scope);
        var employerRegistry = new EfEmployerRegistryStore(context, scope);
        var insuredRegistry = new EfInsuredRegistryStore(context, scope);
        Assert.Single((await employerRegistry.ListAsync(null, 1, 25)).Items);
        Assert.Null(await employerRegistry.GetAsync(otherEmployerId));
        Assert.Single((await insuredRegistry.ListAsync(null, 1, 25)).Items);
        Assert.Null(await insuredRegistry.GetAsync(otherPersonId));
        var mismatchedScopeRegistry = new EfInsuredRegistryStore(context, new FixedOrganizationScopeAccessor(branchId, "DEPARTMENT"));
        Assert.Empty((await mismatchedScopeRegistry.ListAsync(null, 1, 25)).Items);
        Assert.Null(await mismatchedScopeRegistry.GetAsync(personId));
        var registered = await registry.RegisterAsync(new EmploymentDraft(
            personId, employerId, new DateOnly(2026, 1, 1), null, null, null,
            creatorId, "registration-test", branchId));
        Assert.Equal("pending_review", registered.CoverageStatus);

        context.EmploymentRelationships.Add(new EmploymentRelationshipRecord
        {
            Id = otherEmploymentId, OrganizationUnitId = otherBranchId, InsuredPersonId = personId,
            EmployerId = employerId, StartDate = new DateOnly(2026, 2, 1),
            CoverageStatus = "pending_review", CreatedByUserId = creatorId,
            CreatedAt = now, UpdatedAt = now, Version = 1
        });
        await context.SaveChangesAsync();

        var visibleEmployment = await registry.ListAsync(null, 1, 25);
        Assert.Single(visibleEmployment.Items);
        Assert.Equal(registered.Id, visibleEmployment.Items[0].Id);

        context.ChangeTracker.Clear(); // A lifecycle command runs in a new request-scoped unit of work.
        var reviewStore = new EfEmploymentReviewStore(context, scope);
        var queue = await reviewStore.ListPendingAsync(1, 25);
        Assert.Contains(queue.Items, x => x.Id == registered.Id);
        Assert.DoesNotContain(queue.Items, x => x.Id == otherEmploymentId);
        Assert.Empty(await reviewStore.ListEventsAsync(otherEmploymentId, 50));
        var lifecycle = new EfEmploymentLifecycleStore(context, scope);
        Assert.Null(await lifecycle.TransitionAsync(new EmploymentLifecycleCommand(otherEmploymentId, "approve", 1, ActorUserId: approverId)));
        await Assert.ThrowsAsync<EmploymentRegistryConflictException>(() =>
            lifecycle.TransitionAsync(new EmploymentLifecycleCommand(
                registered.Id, "approve", 1, ActorUserId: creatorId)));

        var approved = await lifecycle.TransitionAsync(new EmploymentLifecycleCommand(
            registered.Id, "approve", 1, ReasonCode: "DOCUMENTS_VERIFIED",
            Notes: "Synthetic review completed.", ActorUserId: approverId,
            CorrelationId: "approval-test"));

        Assert.NotNull(approved);
        Assert.Equal("active", approved!.CoverageStatus);
        Assert.Equal(2, approved.Version);

        var events = await context.EmploymentLifecycleEvents.AsNoTracking()
            .Where(x => x.EmploymentRelationshipId == registered.Id)
            .OrderBy(x => x.ResultingVersion)
            .ToListAsync();
        Assert.Equal(2, events.Count);
        Assert.Equal(creatorId, events[0].ActorUserId);
        Assert.Equal("registered", events[0].Action);
        Assert.Equal(approverId, events[1].ActorUserId);
        Assert.Equal("DOCUMENTS_VERIFIED", events[1].ReasonCode);
        Assert.Equal("Synthetic review completed.", events[1].Notes);
        Assert.Equal("approval-test", events[1].CorrelationId);
        var history = await reviewStore.ListEventsAsync(registered.Id, 50);
        Assert.Equal(2, history.Count);
        Assert.Equal("approve", history[0].Action);
        context.ChangeTracker.Clear();
        var persistedStatus = await context.EmploymentRelationships.AsNoTracking().Where(x => x.Id == registered.Id).Select(x => x.CoverageStatus).SingleAsync();
        Assert.Equal("active", persistedStatus);
        var emptyQueue = await reviewStore.ListPendingAsync(1, 25);
        Assert.DoesNotContain(emptyQueue.Items, x => x.Id == registered.Id);

        var immutableEvent = await context.EmploymentLifecycleEvents
            .SingleAsync(x => x.EmploymentRelationshipId == registered.Id &&
                              x.ResultingVersion == 2);
        immutableEvent.Notes = "tampered";
        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
    }
    private sealed class FixedOrganizationScopeAccessor(Guid scopeId, string scopeType = "BRANCH") : IOrganizationScopeAccessor
    {
        public IReadOnlyCollection<OrganizationScopeGrant> Grants => [new OrganizationScopeGrant(scopeType, scopeId)];
    }
}
