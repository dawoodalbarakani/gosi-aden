using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SocialInsurance.Platform.Infrastructure.Identity;

public sealed class IdentityPlatformDbContext(
    DbContextOptions<IdentityPlatformDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    public DbSet<RolePermissionGrant> RolePermissionGrants => Set<RolePermissionGrant>();
    public DbSet<UserOrganizationScope> UserOrganizationScopes => Set<UserOrganizationScope>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("identity_user");
            entity.Property(user => user.DisplayName).HasColumnName("display_name").HasMaxLength(200);
            entity.Property(user => user.IsEnabled).HasColumnName("is_enabled").HasDefaultValue(true).IsRequired();
            entity.Property(user => user.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        });

        builder.Entity<ApplicationRole>(entity =>
        {
            entity.ToTable("identity_role");
            entity.Property(role => role.Description).HasColumnName("description").HasMaxLength(500);
        });

        builder.Entity<IdentityUserRole<Guid>>().ToTable("identity_user_role");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("identity_user_claim");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("identity_user_login");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("identity_role_claim");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("identity_user_token");

        builder.Entity<RolePermissionGrant>(entity =>
        {
            entity.ToTable("identity_role_permission");
            entity.HasKey(grant => new { grant.RoleId, grant.PermissionKey })
                .HasName("pk_identity_role_permission");
            entity.Property(grant => grant.RoleId).HasColumnName("role_id");
            entity.Property(grant => grant.PermissionKey).HasColumnName("permission_key")
                .HasMaxLength(128).IsRequired();
            entity.Property(grant => grant.GrantedAt).HasColumnName("granted_at")
                .HasColumnType("timestamptz");
            entity.HasOne(grant => grant.Role)
                .WithMany(role => role.PermissionGrants)
                .HasForeignKey(grant => grant.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_identity_role_permission_role");
        });

        builder.Entity<UserOrganizationScope>(entity =>
        {
            entity.ToTable("identity_user_scope");
            entity.HasKey(scope => scope.Id).HasName("pk_identity_user_scope");
            entity.Property(scope => scope.Id).HasColumnName("id");
            entity.Property(scope => scope.UserId).HasColumnName("user_id");
            entity.Property(scope => scope.ScopeType).HasColumnName("scope_type")
                .HasMaxLength(32).IsRequired();
            entity.Property(scope => scope.ScopeId).HasColumnName("scope_id").IsRequired();
            entity.Property(scope => scope.AssignedAt).HasColumnName("assigned_at")
                .HasColumnType("timestamptz");
            entity.HasIndex(scope => new { scope.UserId, scope.ScopeType, scope.ScopeId })
                .IsUnique()
                .HasDatabaseName("ux_identity_user_scope_assignment");
            entity.HasOne(scope => scope.User)
                .WithMany(user => user.OrganizationScopes)
                .HasForeignKey(scope => scope.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_identity_user_scope_user");
        });
    }
}
