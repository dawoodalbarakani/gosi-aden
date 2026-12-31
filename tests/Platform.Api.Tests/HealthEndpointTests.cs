using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Platform.Api.Tests;

public sealed class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Live_endpoint_returns_success()
    {
        using var response = await _client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Ready_endpoint_returns_unavailable_when_postgresql_is_not_configured()
    {
        using var response = await _client.GetAsync("/health/ready");

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Platform");
        var expectedStatus = string.IsNullOrWhiteSpace(connectionString)
            ? HttpStatusCode.ServiceUnavailable
            : HttpStatusCode.OK;
        Assert.Equal(expectedStatus, response.StatusCode);
    }

    [Fact]
    public async Task Api_root_reports_product_and_single_institution_mode()
    {
        using var response = await _client.GetAsync("/api/v1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadAsStringAsync();

        Assert.Contains("Universal Social Insurance Management System", payload);
        Assert.Contains("single-institution", payload);
    }
}
