using Microsoft.AspNetCore.Http.HttpResults;
using SocialInsurance.Platform.Abstractions.Employers;
using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Application.Employers;
namespace SocialInsurance.Platform.Api.Employers;
public static class EmployerEndpoints {
 public static IEndpointRouteBuilder MapEmployerEndpoints(this IEndpointRouteBuilder endpoints) {
  var group=endpoints.MapGroup("/api/v1/employers").WithTags("Employers");
  group.MapGet("",async(string? search,int? page,int? pageSize,EmployerRegistrationService service,CancellationToken ct)=>{var result=await service.ListAsync(search,page??1,pageSize??25,ct);return TypedResults.Ok(new EmployerListResponse(result.Items.Select(EmployerResponse.From).ToArray(),result.Page,result.PageSize,result.TotalCount));})
   .RequireAuthorization("Permission:employers.read").WithName("ListEmployers").WithSummary("Search and page the employer registry").Produces<EmployerListResponse>(200).Produces(401).Produces(403);
  group.MapGet("/{id:guid}",async Task<Results<Ok<EmployerResponse>,NotFound>>(Guid id,EmployerRegistrationService service,CancellationToken ct)=>{var employer=await service.GetAsync(id,ct);return employer is null?TypedResults.NotFound():TypedResults.Ok(EmployerResponse.From(employer));})
   .RequireAuthorization("Permission:employers.read").WithName("GetEmployer").WithSummary("Get an employer and its registered identifiers").Produces(401).Produces(403);
  group.MapPost("",async(RegisterEmployerRequest request,EmployerRegistrationService service,CancellationToken ct)=>{
   var result=await service.RegisterAsync(new EmployerDraft(request.EmployerNumber,request.LegalName,request.TradingName,request.EntityTypeCode,request.CountryCode,request.JurisdictionCode,request.RegisteredOn,request.Identifiers?.Select(i=>new EmployerIdentifierDraft(i.IssuingCountryCode,i.IdentifierTypeCode,i.IdentifierValue,i.IsPrimary)).ToArray(),request.OrganizationUnitId),ct);
   if(result.Conflict)return Results.Conflict(new EmployerApiError("EMPLOYER_REGISTRY_CONFLICT",result.Diagnostics.FirstOrDefault()?.Message??"Employer registry conflict."));
   if(!result.Succeeded||result.Employer is null){var errors=result.Diagnostics.GroupBy(d=>d.Path??string.Empty).ToDictionary(g=>g.Key,g=>g.Select(d=>d.Message).ToArray());return Results.ValidationProblem(errors);}
   var response=EmployerResponse.From(result.Employer);return Results.Created($"/api/v1/employers/{response.Id}",response);
  }).RequireAuthorization("Permission:employers.create").WithName("RegisterEmployer").WithSummary("Register an employer for review; lifecycle status is system-controlled").Produces<EmployerResponse>(201).ProducesValidationProblem().Produces(401).Produces(403).Produces(409);
  return endpoints;
 }
}