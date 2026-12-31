using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SocialInsurance.Platform.Infrastructure.Identity;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure.Health;

public sealed class DatabaseReadinessHealthCheck(
    IServiceProvider serviceProvider,
    IConfiguration configuration) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(configuration.GetConnectionString("Platform")))
        {
            return HealthCheckResult.Unhealthy("The Platform PostgreSQL connection string is not configured.");
        }

        await using var scope = serviceProvider.CreateAsyncScope();
        var platformDbContext = scope.ServiceProvider.GetService<PlatformDbContext>();
        if (platformDbContext is null)
        {
            return HealthCheckResult.Unhealthy("Platform PostgreSQL persistence is not registered.");
        }

        try
        {
            if (!await platformDbContext.Database.CanConnectAsync(cancellationToken))
            {
                return HealthCheckResult.Unhealthy("Platform PostgreSQL is not reachable.");
            }

            if (!string.IsNullOrWhiteSpace(configuration.GetConnectionString("Identity")))
            {
                var identityDbContext = scope.ServiceProvider.GetService<IdentityPlatformDbContext>();
                if (identityDbContext is null ||
                    !await identityDbContext.Database.CanConnectAsync(cancellationToken))
                {
                    return HealthCheckResult.Unhealthy("Identity PostgreSQL persistence is not reachable.");
                }
            }

            return HealthCheckResult.Healthy("Configured PostgreSQL databases are reachable.");
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL readiness check failed.");
        }
    }
}
