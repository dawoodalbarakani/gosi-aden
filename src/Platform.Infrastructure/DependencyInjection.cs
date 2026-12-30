using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialInsurance.Platform.Abstractions.Employers;
using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Abstractions.Institution;
using SocialInsurance.Platform.Abstractions.Insured;
using SocialInsurance.Platform.Abstractions.Organization;
using SocialInsurance.Platform.Application.Organization;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Infrastructure.Health;
using SocialInsurance.Platform.Infrastructure.Identity;
using SocialInsurance.Platform.Infrastructure.Persistence;
namespace SocialInsurance.Platform.Infrastructure;
public static class DependencyInjection {
 public static IServiceCollection AddPlatformInfrastructure(this IServiceCollection services,IConfiguration configuration) {
  var platformConnectionString=configuration.GetConnectionString("Platform");
  if(!string.IsNullOrWhiteSpace(platformConnectionString)){services.AddDbContext<PlatformDbContext>(options=>options.UseNpgsql(platformConnectionString));services.AddScoped<IInstitutionProfileStore,EfInstitutionProfileStore>();services.AddScoped<IOrganizationUnitStore,EfOrganizationUnitStore>();services.AddScoped<IEmployerRegistryStore,EfEmployerRegistryStore>();services.AddScoped<IInsuredRegistryStore,EfInsuredRegistryStore>();services.AddScoped<IEmploymentRegistryStore,EfEmploymentRegistryStore>();services.AddScoped<IEmploymentLifecycleStore,EfEmploymentLifecycleStore>();services.AddScoped<IEmploymentReviewStore,EfEmploymentReviewStore>();}
  var identityConnectionString=configuration.GetConnectionString("Identity");
  if(!string.IsNullOrWhiteSpace(identityConnectionString)){
   services.AddDbContext<IdentityPlatformDbContext>(options=>options.UseNpgsql(identityConnectionString,postgres=>postgres.MigrationsHistoryTable("__IdentityMigrationsHistory")));
   services.AddIdentityCore<ApplicationUser>(options=>{options.User.RequireUniqueEmail=true;options.Password.RequiredLength=14;options.Password.RequireDigit=true;options.Password.RequireLowercase=true;options.Password.RequireUppercase=true;options.Password.RequireNonAlphanumeric=true;options.Lockout.AllowedForNewUsers=true;options.Lockout.MaxFailedAccessAttempts=5;options.Lockout.DefaultLockoutTimeSpan=TimeSpan.FromMinutes(15);}).AddRoles<ApplicationRole>().AddEntityFrameworkStores<IdentityPlatformDbContext>();
   services.AddScoped<ILocalIdentityResolver,EfLocalIdentityResolver>();services.AddScoped<IIdentityAuditWriter,EfIdentityAuditWriter>();services.AddHttpContextAccessor();services.AddSingleton(TimeProvider.System);
  } else {services.AddScoped<ILocalIdentityResolver,DenyAllLocalIdentityResolver>();}
  services.AddHttpContextAccessor();services.AddScoped<IOrganizationScopeAccessor,HttpOrganizationScopeAccessor>();services.AddHealthChecks().AddCheck<DatabaseReadinessHealthCheck>("postgresql",tags:["ready"]);return services;
 }
}