using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialInsurance.Platform.Infrastructure.Health;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPlatformInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Platform");
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddDbContext<PlatformDbContext>(options =>
                options.UseNpgsql(connectionString));
            services.AddScoped<SocialInsurance.Platform.Abstractions.Institution.IInstitutionProfileStore, EfInstitutionProfileStore>();
        }

        services.AddHealthChecks()
            .AddCheck<DatabaseReadinessHealthCheck>("postgresql", tags: ["ready"]);

        return services;
    }
}
