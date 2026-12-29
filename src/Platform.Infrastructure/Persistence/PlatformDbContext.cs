using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;

namespace SocialInsurance.Platform.Infrastructure.Persistence;

public sealed class PlatformDbContext(DbContextOptions<PlatformDbContext> options) : DbContext(options)
{
    public DbSet<InstallationRecord> Installations => Set<InstallationRecord>();
    public DbSet<InstitutionProfileRecord> InstitutionProfiles => Set<InstitutionProfileRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InstallationRecord>(entity =>
        {
            entity.ToTable("installation", table =>
                table.HasCheckConstraint("ck_installation_singleton_key", "singleton_key = 1"));
            entity.HasKey(x => x.Id).HasName("pk_installation");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.SingletonKey).HasColumnName("singleton_key").HasDefaultValue(1).IsRequired();
            entity.Property(x => x.ProductVersion).HasColumnName("product_version").HasColumnType("text").IsRequired();
            entity.Property(x => x.Environment).HasColumnName("environment").HasColumnType("text").IsRequired();
            entity.Property(x => x.LifecycleState).HasColumnName("lifecycle_state").HasColumnType("text").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
            entity.HasIndex(x => x.SingletonKey).IsUnique().HasDatabaseName("ux_installation_singleton_key");
        });

        modelBuilder.Entity<InstitutionProfileRecord>(entity =>
        {
            entity.ToTable("institution_profile");
            entity.HasKey(x => x.Id).HasName("pk_institution_profile");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.InstallationId).HasColumnName("installation_id");
            entity.Property(x => x.OfficialName).HasColumnName("official_name").HasColumnType("text").IsRequired();
            entity.Property(x => x.ShortName).HasColumnName("short_name").HasColumnType("text");
            entity.Property(x => x.CountryCode).HasColumnName("country_code").HasColumnType("text").IsRequired();
            entity.Property(x => x.JurisdictionCode).HasColumnName("jurisdiction_code").HasColumnType("text").IsRequired();
            entity.Property(x => x.DefaultLanguage).HasColumnName("default_language").HasColumnType("text").IsRequired();
            entity.Property(x => x.TimeZone).HasColumnName("time_zone").HasColumnType("text").IsRequired();
            entity.Property(x => x.ProfileVersion).HasColumnName("profile_version").HasDefaultValue(1).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasColumnType("text").HasDefaultValue("draft").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");
            entity.HasIndex(x => x.InstallationId).IsUnique()
                .HasDatabaseName("ux_institution_profile_installation_id");
            entity.HasOne(x => x.Installation)
                .WithOne(x => x.InstitutionProfile)
                .HasForeignKey<InstitutionProfileRecord>(x => x.InstallationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_institution_profile_installation_installation_id");
        });
    }
}
