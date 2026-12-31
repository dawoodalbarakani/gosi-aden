using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Identity;
using Xunit;

namespace Platform.Api.Tests;

public sealed class IdentityAuditAppendOnlyTests
{
    [Fact]
    public void Updating_an_audit_event_is_rejected_before_database_io()
    {
        using var db = CreateContext();
        var auditEvent = new IdentityAuditEvent
        {
            Id = Guid.NewGuid(),
            Action = "identity.user.updated",
            TargetType = "user",
            TargetId = Guid.NewGuid().ToString("D")
        };
        db.AuditEvents.Attach(auditEvent);
        db.Entry(auditEvent).State = EntityState.Modified;

        var error = Assert.Throws<InvalidOperationException>(() => db.SaveChanges());

        Assert.Contains("append-only", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Deleting_an_audit_event_is_rejected_before_database_io()
    {
        using var db = CreateContext();
        var auditEvent = new IdentityAuditEvent
        {
            Id = Guid.NewGuid(),
            Action = "identity.user.updated",
            TargetType = "user",
            TargetId = Guid.NewGuid().ToString("D")
        };
        db.AuditEvents.Attach(auditEvent);
        db.Entry(auditEvent).State = EntityState.Deleted;

        Assert.Throws<InvalidOperationException>(() => db.SaveChanges());
    }

    private static IdentityPlatformDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<IdentityPlatformDbContext>()
            .UseNpgsql("Host=localhost;Database=identity_test;Username=test;Password=test")
            .Options;
        return new IdentityPlatformDbContext(options);
    }
}
