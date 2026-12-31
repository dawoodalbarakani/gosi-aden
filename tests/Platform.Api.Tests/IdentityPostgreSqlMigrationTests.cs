using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Identity;
using Xunit;

namespace Platform.Api.Tests;

public sealed class IdentityPostgreSqlMigrationTests
{
    [Fact]
    public async Task Identity_migration_applies_and_persists_user_role_scope_and_audit_records()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Platform");
        Assert.False(string.IsNullOrWhiteSpace(connectionString),
            "The PostgreSQL CI service must provide ConnectionStrings__Platform.");

        var options = new DbContextOptionsBuilder<IdentityPlatformDbContext>()
            .UseNpgsql(
                connectionString,
                postgres => postgres.MigrationsHistoryTable("__IdentityMigrationsHistory"))
            .Options;

        await using var context = new IdentityPlatformDbContext(options);
        await context.Database.MigrateAsync();

        var requiredTables = new[]
        {
            "identity_user",
            "identity_role",
            "identity_user_role",
            "identity_role_permission",
            "identity_user_scope",
            "identity_audit_event"
        };

        foreach (var table in requiredTables)
        {
            var qualifiedTable = $"public.{table}";
            var exists = await context.Database.SqlQuery<bool>(
                $"SELECT to_regclass({qualifiedTable}) IS NOT NULL AS \"Value\"")
                .SingleAsync();
            Assert.True(exists, $"Expected PostgreSQL table '{table}' to exist.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "identity-migration-test",
            NormalizedUserName = "IDENTITY-MIGRATION-TEST",
            DisplayName = "Synthetic CI User",
            IsEnabled = true
        };
        var role = new ApplicationRole
        {
            Id = Guid.NewGuid(),
            Name = "CI Auditor",
            NormalizedName = "CI AUDITOR"
        };

        context.Users.Add(user);
        context.Roles.Add(role);
        context.RolePermissionGrants.Add(new RolePermissionGrant
        {
            RoleId = role.Id,
            PermissionKey = "audit.read"
        });
        context.UserOrganizationScopes.Add(new UserOrganizationScope
        {
            UserId = user.Id,
            ScopeType = "branch",
            ScopeId = Guid.NewGuid()
        });
        context.AuditEvents.Add(new IdentityAuditEvent
        {
            ActorUserId = user.Id,
            Action = "identity.test",
            TargetType = "user",
            TargetId = user.Id.ToString(),
            ChangeSummaryJson = """{"source":"ci","synthetic":true}"""
        });

        await context.SaveChangesAsync();

        Assert.Equal(1, await context.Users.CountAsync(candidate => candidate.Id == user.Id));
        Assert.Equal(1, await context.RolePermissionGrants.CountAsync());
        Assert.Equal(1, await context.UserOrganizationScopes.CountAsync());
        Assert.Equal(1, await context.AuditEvents.CountAsync());

        context.ChangeTracker.Clear();
        context.RolePermissionGrants.Add(new RolePermissionGrant
        {
            RoleId = role.Id,
            PermissionKey = "audit.read"
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}
