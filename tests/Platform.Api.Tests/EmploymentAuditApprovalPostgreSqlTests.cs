using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Infrastructure.Persistence;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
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
        var employerId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        context.InsuredPeople.Add(new InsuredPersonRecord
        {
            Id = personId,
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
            EmployerNumber = $"AUDI-E-{Guid.NewGuid():N}",
            LegalName = "Synthetic Audit Employer",
            EntityTypeCode = "COMPANY",
            CountryCode = "ZZ",
            JurisdictionCode = "TEST",
            Status = "active",
            CreatedAt = now,
            UpdatedAt = now
        });
        await context.SaveChangesAsync();

        var registry = new EfEmploymentRegistryStore(context);
        var registered = await registry.RegisterAsync(new EmploymentDraft(
            personId, employerId, new DateOnly(2026, 1, 1), null, null, null,
            creatorId, "registration-test"));
        Assert.Equal("pending_review", registered.CoverageStatus);

        context.ChangeTracker.Clear(); // A lifecycle command runs in a new request-scoped unit of work.
        var reviewStore = new EfEmploymentReviewStore(context);
        var queue = await reviewStore.ListPendingAsync(1, 25);
        Assert.Contains(queue.Items, x => x.Id == registered.Id);
        var lifecycle = new EfEmploymentLifecycleStore(context);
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
        var emptyQueue = await reviewStore.ListPendingAsync(1, 25);
        Assert.DoesNotContain(emptyQueue.Items, x => x.Id == registered.Id);

        var immutableEvent = await context.EmploymentLifecycleEvents
            .SingleAsync(x => x.EmploymentRelationshipId == registered.Id &&
                              x.ResultingVersion == 2);
        immutableEvent.Notes = "tampered";
        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
    }
}
