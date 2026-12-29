using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using SocialInsurance.Platform.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.MapHealthChecks("/health/live", new HealthCheckOptions());
app.MapHealthChecks("/health/ready", new HealthCheckOptions());

app.MapGet("/api/v1", () => Results.Ok(new
{
    product = "Universal Social Insurance Management System",
    deploymentModel = "single-institution",
    apiVersion = "v1",
    legalRulesActivation = "approval-required"
}))
.WithName("GetPlatformInformation")
.WithTags("Platform");

app.Run();

public partial class Program
{
}
