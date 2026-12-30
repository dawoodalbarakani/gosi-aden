using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Api.Authentication;
using SocialInsurance.Platform.Infrastructure;
using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Abstractions.Configuration;
using SocialInsurance.Platform.Application.Configuration;
using SocialInsurance.Platform.Application.Institution;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

var oidcConfigurationErrors = OidcAuthenticationConfiguration.Validate(
    builder.Configuration,
    builder.Environment.IsDevelopment());
if (oidcConfigurationErrors.Count > 0)
{
    throw new InvalidOperationException(
        "Invalid OIDC authentication configuration:" + Environment.NewLine +
        string.Join(Environment.NewLine, oidcConfigurationErrors));
}

if (!builder.Environment.IsDevelopment() &&
    string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("Identity")))
{
    throw new InvalidOperationException(
        "ConnectionStrings:Identity must be configured outside the Development environment.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Authentication:Authority"];
        options.Audience = builder.Configuration["Authentication:Audience"];
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.MapInboundClaims = false;
    });
builder.Services.AddScoped<IClaimsTransformation, LocalIdentityClaimsTransformation>();
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, OrganizationScopeAuthorizationHandler>();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IConfigurationPayloadValidator, InstitutionConfigurationPayloadValidator>();
builder.Services.AddSingleton<ConfigurationPackageValidationService>();
builder.Services.AddScoped<InstitutionSetupService>();
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);
builder.Services.AddPlatformInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi();
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapGet("/api/v1", () => TypedResults.Ok(new
{
    product = "Universal Social Insurance Management System",
    deploymentModel = "single-institution",
    apiVersion = "v1",
    persistence = "postgresql",
    legalRulesActivation = "approval-required"
}))
.WithName("GetPlatformInformation")
.WithTags("Platform")
.WithSummary("Get platform information")
.Produces(StatusCodes.Status200OK);

app.MapGet("/api/v1/dashboard/overview", () => TypedResults.Ok(new DashboardOverviewResponse(
    "unavailable",
    DateTimeOffset.UtcNow,
    null,
    Array.Empty<DashboardMetric>(),
    new Dictionary<string, int>(),
    Array.Empty<DashboardTaskItem>(),
    Array.Empty<DashboardActivityItem>(),
    ["DASHBOARD_DOMAIN_DATA_NOT_AVAILABLE"])))
.RequireAuthorization()
.WithName("GetDashboardOverview")
.WithTags("Dashboard")
.WithSummary("Get the authenticated user dashboard overview for the institution scope")
.Produces<DashboardOverviewResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized);
app.MapPost("/api/v1/configuration/validate", (ValidateConfigurationRequest request, ConfigurationPackageValidationService validator) =>
{
    var result = validator.Validate(new ConfigurationPackageDraft(
        request.PackageType,
        request.Version,
        request.SchemaVersion,
        request.EffectiveFrom,
        request.EffectiveTo,
        request.Payload));

    return TypedResults.Ok(result);
})
.WithName("ValidateConfigurationPackage")
.WithTags("Configuration")
.WithSummary("Validate a versioned configuration package without persisting it")
.Produces<ConfigurationValidationResult>(StatusCodes.Status200OK);

app.Run();

public partial class Program
{
}
