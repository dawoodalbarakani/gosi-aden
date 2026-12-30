using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using SocialInsurance.Platform.Infrastructure.Authorization;
using SocialInsurance.Platform.Api.Authentication;
using SocialInsurance.Platform.Api.Employers;
using SocialInsurance.Platform.Api.Insured;
using SocialInsurance.Platform.Api.Employment;
using SocialInsurance.Platform.Api.Organization;
using SocialInsurance.Platform.Application.Organization;
using SocialInsurance.Platform.Infrastructure;
using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Abstractions.Configuration;
using SocialInsurance.Platform.Application.Configuration;
using SocialInsurance.Platform.Application.Employers;
using SocialInsurance.Platform.Application.Insured;
using SocialInsurance.Platform.Application.Employment;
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

if (!builder.Environment.IsDevelopment() &&
    string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("Platform")))
{
    throw new InvalidOperationException(
        "ConnectionStrings:Platform must be configured outside the Development environment.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Provide a valid access token issued by the configured OIDC provider."
        };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, _) =>
    {
        var requiresAuthorization = context.Description.ActionDescriptor.EndpointMetadata
            .OfType<IAuthorizeData>()
            .Any();

        if (requiresAuthorization)
        {
            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
                }
            ];
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddSingleton<IConfigurationPayloadValidator, InstitutionConfigurationPayloadValidator>();
builder.Services.AddSingleton<ConfigurationPackageValidationService>();
builder.Services.AddScoped<InstitutionSetupService>();
builder.Services.AddScoped<EmployerRegistrationService>();
builder.Services.AddScoped<InsuredRegistrationService>();
builder.Services.AddScoped<EmploymentRegistrationService>();
builder.Services.AddScoped<EmploymentLifecycleService>();
builder.Services.AddScoped<EmploymentReviewService>();
builder.Services.AddScoped<OrganizationUnitService>();
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);

builder.Services.AddPlatformInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

var apiDocumentationEnabled = builder.Configuration.GetValue<bool?>("ApiDocumentation:Enabled")
    ?? builder.Environment.IsDevelopment();

if (apiDocumentationEnabled)
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = "docs";
        options.SwaggerEndpoint("/openapi/v1.json", "Social Insurance Platform API v1");
        options.DocumentTitle = "Social Insurance Platform API";
        options.DisplayRequestDuration();
    });
}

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
.Produces(200);

app.MapGet("/api/v1/dashboard/overview", () => TypedResults.Ok(
    new DashboardOverviewResponse(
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
.Produces<DashboardOverviewResponse>(200)
.Produces(401);

app.MapEmployerEndpoints();
app.MapInsuredEndpoints();
app.MapEmploymentEndpoints();
app.MapEmploymentLifecycleEndpoints();
app.MapEmploymentReviewEndpoints();
app.MapOrganizationUnitEndpoints();

app.MapPost(
    "/api/v1/configuration/validate",
    (ValidateConfigurationRequest request, ConfigurationPackageValidationService validator) =>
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
    .Produces<ConfigurationValidationResult>(200);

app.Run();

public partial class Program { }
