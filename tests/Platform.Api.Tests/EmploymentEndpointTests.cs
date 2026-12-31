using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
namespace Platform.Api.Tests;
public sealed class EmploymentEndpointTests:IClassFixture<WebApplicationFactory<Program>> {
 private readonly HttpClient _client;public EmploymentEndpointTests(WebApplicationFactory<Program> factory){_client=factory.CreateClient();}
 [Theory][InlineData("GET","/api/v1/employments")][InlineData("POST","/api/v1/employments")][InlineData("POST","/api/v1/employments/00000000-0000-0000-0000-000000000001/lifecycle")][InlineData("GET","/api/v1/employment-review/queue")][InlineData("GET","/api/v1/employment-review/00000000-0000-0000-0000-000000000001/history")] public async Task Employment_endpoints_reject_anonymous_requests(string method,string path){using var request=new HttpRequestMessage(new HttpMethod(method),path);if(method=="POST")request.Content=new StringContent("{}",System.Text.Encoding.UTF8,"application/json");using var response=await _client.SendAsync(request);Assert.Equal(HttpStatusCode.Unauthorized,response.StatusCode);}
}