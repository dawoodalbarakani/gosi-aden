using System.Net;
using System.Text.Json;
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
    public async Task Swagger_ui_is_available_at_docs()
    {
        using var response = await _client.GetAsync("/docs/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("text/html", response.Content.Headers.ContentType?.MediaType);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("swagger-ui", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/openapi/v1.json", html);
    }

    [Fact]
    public async Task OpenApi_document_describes_routes_and_bearer_security()
    {
        using var response = await _client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("application/json", response.Content.Headers.ContentType?.MediaType);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;

        Assert.Equal("3.1.1", root.GetProperty("openapi").GetString());
        Assert.Contains("GetPlatformInformation", root.GetProperty("paths").GetProperty("/api/v1")
            .GetProperty("get").GetProperty("operationId").GetString());
        Assert.True(root.GetProperty("paths").TryGetProperty("/api/v1/dashboard/overview", out var dashboard));
        Assert.True(dashboard.GetProperty("get").GetProperty("security").EnumerateArray().Any());
        Assert.True(root.GetProperty("paths").TryGetProperty("/api/v1/configuration/validate", out var configuration));
        Assert.False(configuration.GetProperty("post").TryGetProperty("security", out _));

        var bearer = root.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        Assert.Equal("http", bearer.GetProperty("type").GetString());
        Assert.Equal("bearer", bearer.GetProperty("scheme").GetString());
        Assert.Equal("JWT", bearer.GetProperty("bearerFormat").GetString());
    }
}
