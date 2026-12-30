using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialInsurance.Platform.Infrastructure.Health;
using SocialInsurance.Platform.Infrastructure.Identity;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPlatformInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var platformConnectionString = configuration.GetConnectionString("Platform");
        if (!string.IsNullOrWhiteSpace(platformConnectionString))
        {
            services.AddDbContext<PlatformDbContext>(options =>
                options.UseNpgsql(platformConnectionString));
            services.AddScoped<SocialInsurance.Platform.Abstractions.Institution.IInstitutionProfileStore, EfInstitutionProfileStore>();
        }

        var identityConnectionString = configuration.GetConnectionString("Identity");
        if (!string.IsNullOrWhiteSpace(identityConnectionString))
        {
            services.AddDbContext<IdentityPlatformDbContext>(options =>
                options.UseNpgsql(
                    identityConnectionString,
                    postgres => postgres.MigrationsHistoryTable("__IdentityMigrationsHistory")));

            services.AddIdentityCore<ApplicationUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequiredLength = 14;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<IdentityPlatformDbContext>();

            services.AddScoped<ILocalIdentityResolver, EfLocalIdentityResolver>();
            services.AddScoped<IIdentityAuditWriter, EfIdentityAuditWriter>();
            services.AddHttpContextAccessor();
            services.AddSingleton(TimeProvider.System);
        }
        else
        {
            services.AddScoped<ILocalIdentityResolver, DenyAllLocalIdentityResolver>();
        }

        services.AddHealthChecks()
            .AddCheck<DatabaseReadinessHealthCheck>("postgresql", tags: ["ready"]);

        return services;
    }
}
