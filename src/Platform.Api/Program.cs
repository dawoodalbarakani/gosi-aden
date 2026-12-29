using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SocialInsurance.Platform.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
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

var api = app.MapGroup("/api/v1").WithOpenApi();

api.MapGet("/", () => TypedResults.Ok(new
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

app.Run();

public partial class Program
{
}
