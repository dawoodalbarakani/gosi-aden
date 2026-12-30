using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Identity;
using Xunit;

namespace Platform.Api.Tests;

public sealed class IdentityPersistenceModelTests
{
    [Fact]
    public void Identity_model_uses_guid_keys_and_unique_normalized_user_names()
    {
        using var context = CreateContext();
        var model = context.Model;
        var user = model.FindEntityType(typeof(ApplicationUser));

        Assert.NotNull(user);
        Assert.Equal(typeof(Guid), user!.FindPrimaryKey()!.Properties.Single().ClrType);
        Assert.Contains(user.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual(["NormalizedUserName"]));
    }

    [Fact]
    public void Role_permissions_reject_duplicate_grants_for_the_same_role_and_key()
    {
        using var context = CreateContext();
        var entity = context.Model
            .FindEntityType(typeof(RolePermissionGrant));

        Assert.NotNull(entity);
        var primaryKey = entity!.FindPrimaryKey();
        Assert.NotNull(primaryKey);
        Assert.Equal(
            new[] { nameof(RolePermissionGrant.RoleId), nameof(RolePermissionGrant.PermissionKey) },
            primaryKey!.Properties.Select(property => property.Name));
    }

    [Fact]
    public void User_scope_assignments_are_unique_per_user_scope_kind_and_scope_id()
    {
        using var context = CreateContext();
        var entity = context.Model
            .FindEntityType(typeof(UserOrganizationScope));

        Assert.NotNull(entity);
        Assert.Contains(entity!.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual(
            [
                nameof(UserOrganizationScope.UserId),
                nameof(UserOrganizationScope.ScopeType),
                nameof(UserOrganizationScope.ScopeId)
            ]));
    }


    [Fact]
    public void Identity_audit_events_are_indexed_structured_and_restrict_actor_deletion()
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(typeof(IdentityAuditEvent));

        Assert.NotNull(entity);
        Assert.Equal("identity_audit_event", entity!.GetTableName());
        Assert.Equal("jsonb", entity.FindProperty(nameof(IdentityAuditEvent.ChangeSummaryJson))!
            .GetColumnType());
        Assert.Contains(entity.GetIndexes(), index =>
            index.Properties.Select(property => property.Name)
                .SequenceEqual([nameof(IdentityAuditEvent.OccurredAt)]));
        Assert.Contains(entity.GetIndexes(), index =>
            index.Properties.Select(property => property.Name)
                .SequenceEqual([
                    nameof(IdentityAuditEvent.TargetType),
                    nameof(IdentityAuditEvent.TargetId)
                ]));

        var actorRelationship = entity.GetForeignKeys().Single(foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(ApplicationUser));
        Assert.Equal(DeleteBehavior.Restrict, actorRelationship.DeleteBehavior);
        Assert.True(actorRelationship.Properties.Single().IsNullable);
    }

    private static IdentityPlatformDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<IdentityPlatformDbContext>()
            .UseNpgsql("Host=localhost;Database=social_insurance;Username=ci;Password=ci")
            .Options;
        return new IdentityPlatformDbContext(options);
    }
}
