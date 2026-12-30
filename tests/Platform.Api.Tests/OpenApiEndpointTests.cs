using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Platform.Api.Tests;

public sealed class OpenApiEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OpenApiEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task OpenApi_document_is_available()
    {
        using var response = await _client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("application/json", response.Content.Headers.ContentType?.MediaType);
        var document = await response.Content.ReadAsStringAsync();
        Assert.Contains("GetPlatformInformation", document);
        Assert.Contains("/api/v1", document);
        Assert.Contains("/api/v1/dashboard/overview", document);
        Assert.Contains("/api/v1/configuration/validate", document);
    }
}
