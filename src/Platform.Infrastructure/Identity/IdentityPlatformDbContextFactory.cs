using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SocialInsurance.Platform.Infrastructure.Identity;

/// <summary>
/// Supplies isolated design-time options for the identity persistence context.
/// Runtime configuration is registered separately by the application host.
/// </summary>
public sealed class IdentityPlatformDbContextFactory
    : IDesignTimeDbContextFactory<IdentityPlatformDbContext>
{
    public IdentityPlatformDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Identity")
            ?? "Host=localhost;Database=social_insurance_identity;Username=ci;Password=ci";

        var options = new DbContextOptionsBuilder<IdentityPlatformDbContext>()
            .UseNpgsql(
                connectionString,
                postgres => postgres.MigrationsHistoryTable("__IdentityMigrationsHistory"))
            .Options;

        return new IdentityPlatformDbContext(options);
    }
}
