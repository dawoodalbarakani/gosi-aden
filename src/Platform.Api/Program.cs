using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SocialInsurance.Platform.Infrastructure;
using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Abstractions.Configuration;
using SocialInsurance.Platform.Application.Configuration;
using SocialInsurance.Platform.Application.Institution;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IConfigurationPayloadValidator, InstitutionConfigurationPayloadValidator>();
builder.Services.AddSingleton<ConfigurationPackageValidationService>();
builder.Services.AddScoped<InstitutionSetupService>();
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);
builder.Services.AddPlatformInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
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
