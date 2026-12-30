using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Persistence;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using Xunit;

namespace Platform.Api.Tests;

public sealed class PostgreSqlMigrationTests
{
    [Fact]
    public async Task Initial_migration_applies_and_database_rejects_a_second_institution_profile()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Platform");
        Assert.False(string.IsNullOrWhiteSpace(connectionString),
            "The PostgreSQL CI service must provide ConnectionStrings__Platform.");

        var options = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var context = new PlatformDbContext(options);
        await context.Database.MigrateAsync();

        var installation = new InstallationRecord
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTimeOffset.UtcNow,
            ProductVersion = "0.1.0",
            Environment = "test",
            LifecycleState = "unprovisioned"
        };

        context.Installations.Add(installation);
        context.InstitutionProfiles.Add(CreateProfile(installation.Id));
        await context.SaveChangesAsync();

        await using (var duplicateProfileContext = new PlatformDbContext(options))
        {
            duplicateProfileContext.InstitutionProfiles.Add(CreateProfile(installation.Id));
            await Assert.ThrowsAsync<DbUpdateException>(() => duplicateProfileContext.SaveChangesAsync());
        }

        await using var secondContext = new PlatformDbContext(options);
        secondContext.Installations.Add(new InstallationRecord
        {
            Id = Guid.NewGuid(),
            SingletonKey = 1,
            CreatedAt = DateTimeOffset.UtcNow,
            ProductVersion = "0.1.0",
            Environment = "test",
            LifecycleState = "unprovisioned"
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => secondContext.SaveChangesAsync());
    }

    private static InstitutionProfileRecord CreateProfile(Guid installationId) => new()
    {
        Id = Guid.NewGuid(),
        InstallationId = installationId,
        OfficialName = "Synthetic Social Insurance Institution",
        CountryCode = "ZZ",
        JurisdictionCode = "TEST",
        DefaultLanguage = "ar",
        TimeZone = "UTC",
        ProfileVersion = 1,
        Status = "draft",
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}
