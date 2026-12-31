using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Platform.Api.Tests;

public sealed class DashboardOverviewEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DashboardOverviewEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Dashboard_overview_requires_an_authenticated_local_identity()
    {
        using var response = await _client.GetAsync("/api/v1/dashboard/overview?period=30d");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}