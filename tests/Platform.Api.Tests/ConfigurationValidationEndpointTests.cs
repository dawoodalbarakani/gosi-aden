using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Platform.Api.Tests;

public sealed class ConfigurationValidationEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConfigurationValidationEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Validates_an_institution_configuration_without_persisting_it()
    {
        var request = new
        {
            packageType = "institution",
            version = 1,
            schemaVersion = "1.0",
            effectiveFrom = (DateTimeOffset?)null,
            effectiveTo = (DateTimeOffset?)null,
            payload = new
            {
                officialName = "Synthetic Institution",
                countryCode = "ZZ",
                jurisdictionCode = "TEST",
                defaultLanguage = "ar",
                timeZone = "UTC"
            }
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/configuration/validate", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"isValid\":true", result);
    }

    [Fact]
    public async Task Returns_diagnostics_for_invalid_institution_configuration()
    {
        var request = new
        {
            packageType = "institution",
            version = 1,
            schemaVersion = "1.0",
            effectiveFrom = (DateTimeOffset?)null,
            effectiveTo = (DateTimeOffset?)null,
            payload = new { officialName = "Incomplete" }
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/configuration/validate", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"isValid\":false", result);
        Assert.Contains("INSTITUTION_COUNTRY_CODE_REQUIRED", result);
    }
}
