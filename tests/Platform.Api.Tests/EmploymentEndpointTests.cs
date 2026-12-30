using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
namespace Platform.Api.Tests;
public sealed class EmploymentEndpointTests:IClassFixture<WebApplicationFactory<Program>> {
 private readonly HttpClient _client;public EmploymentEndpointTests(WebApplicationFactory<Program> factory){_client=factory.CreateClient();}
 [Theory][InlineData("GET")][InlineData("POST")] public async Task Employment_endpoints_reject_anonymous_requests(string method){using var request=new HttpRequestMessage(new HttpMethod(method),"/api/v1/employments");if(method=="POST")request.Content=new StringContent("{}",System.Text.Encoding.UTF8,"application/json");using var response=await _client.SendAsync(request);Assert.Equal(HttpStatusCode.Unauthorized,response.StatusCode);}
}