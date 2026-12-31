using Microsoft.AspNetCore.Http.HttpResults;
using SocialInsurance.Platform.Abstractions.Insured;
using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Application.Insured;
namespace SocialInsurance.Platform.Api.Insured;
public static class InsuredEndpoints {
 public static IEndpointRouteBuilder MapInsuredEndpoints(this IEndpointRouteBuilder endpoints){
  var group=endpoints.MapGroup("/api/v1/insured").WithTags("Insured persons");
  group.MapGet("",async(string? search,int? page,int? pageSize,InsuredRegistrationService service,CancellationToken ct)=>{var result=await service.ListAsync(search,page??1,pageSize??25,ct);return TypedResults.Ok(new InsuredPersonListResponse(result.Items.Select(InsuredPersonResponse.From).ToArray(),result.Page,result.PageSize,result.TotalCount));}).RequireAuthorization("Permission:insured.read").WithName("ListInsuredPersons").WithSummary("Search and page the insured-person registry").Produces<InsuredPersonListResponse>(200).Produces(401).Produces(403);
  group.MapGet("/{id:guid}",async Task<Results<Ok<InsuredPersonResponse>,NotFound>>(Guid id,InsuredRegistrationService service,CancellationToken ct)=>{var person=await service.GetAsync(id,ct);return person is null?TypedResults.NotFound():TypedResults.Ok(InsuredPersonResponse.From(person));}).RequireAuthorization("Permission:insured.read").WithName("GetInsuredPerson").WithSummary("Get an insured-person record and identifiers").Produces(401).Produces(403);
  group.MapPost("",async(RegisterInsuredPersonRequest request,InsuredRegistrationService service,CancellationToken ct)=>{
   var result=await service.RegisterAsync(new InsuredPersonDraft(request.PersonNumber,request.GivenName,request.FamilyName,request.OtherNames,request.DateOfBirth,request.SexCode,request.CountryCode,request.JurisdictionCode,request.Identifiers?.Select(x=>new InsuredIdentifierDraft(x.IssuingCountryCode,x.IdentifierTypeCode,x.IdentifierValue,x.IsPrimary)).ToArray(),request.OrganizationUnitId),ct);
   if(result.Conflict)return Results.Conflict(new EmployerApiError("INSURED_REGISTRY_CONFLICT",result.Diagnostics.FirstOrDefault()?.Message??"Insured registry conflict."));
   if(!result.Succeeded||result.Person is null)return Results.ValidationProblem(result.Diagnostics.GroupBy(x=>x.Path??string.Empty).ToDictionary(g=>g.Key,g=>g.Select(x=>x.Message).ToArray()));
   var response=InsuredPersonResponse.From(result.Person);return Results.Created($"/api/v1/insured/{response.Id}",response);
  }).RequireAuthorization("Permission:insured.create").WithName("RegisterInsuredPerson").WithSummary("Register an insured person for review; status is system-controlled").Produces<InsuredPersonResponse>(201).ProducesValidationProblem().Produces(401).Produces(403).Produces(409);
  return endpoints;
 }
}
