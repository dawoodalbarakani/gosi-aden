using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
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
        var dbContext = scope.ServiceProvider.GetService<PlatformDbContext>();
        if (dbContext is null)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL persistence is not registered.");
        }

        try
        {
            var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);
            return canConnect
                ? HealthCheckResult.Healthy("PostgreSQL is reachable.")
                : HealthCheckResult.Unhealthy("PostgreSQL is not reachable.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL readiness check failed.");
        }
    }
}
