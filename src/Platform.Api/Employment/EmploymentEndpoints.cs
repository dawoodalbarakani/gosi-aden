using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Application.Employment;
using SocialInsurance.Platform.Infrastructure.Authorization;
namespace SocialInsurance.Platform.Api.Employment;
public static class EmploymentEndpoints {
 public static IEndpointRouteBuilder MapEmploymentEndpoints(this IEndpointRouteBuilder endpoints){
  var group=endpoints.MapGroup("/api/v1/employments").WithTags("Employment and coverage");
  group.MapGet("",async(Guid? insuredPersonId,int? page,int? pageSize,EmploymentRegistrationService service,CancellationToken ct)=>{var result=await service.ListAsync(insuredPersonId,page??1,pageSize??25,ct);return TypedResults.Ok(new EmploymentListResponse(result.Items.Select(EmploymentResponse.From).ToArray(),result.Page,result.PageSize,result.TotalCount));}).RequireAuthorization("Permission:employment.read").WithName("ListEmploymentRelationships").Produces<EmploymentListResponse>(200).Produces(401).Produces(403);
  group.MapPost("",async(RegisterEmploymentRequest request,HttpContext context,EmploymentRegistrationService service,CancellationToken ct)=>{if(!Guid.TryParse(context.User.FindFirst(IdentityClaimTypes.LocalUserId)?.Value,out var actorId))return Results.Forbid();var result=await service.RegisterAsync(new EmploymentDraft(request.InsuredPersonId,request.EmployerId,request.StartDate,request.EndDate,request.JobClassificationCode,request.WorkLocationCode,actorId,context.TraceIdentifier,request.OrganizationUnitId),ct);if(result.Conflict)return Results.Conflict(new EmployerApiError("EMPLOYMENT_REGISTRY_CONFLICT",result.Diagnostics[0].Message));if(!result.Succeeded||result.Employment is null)return Results.ValidationProblem(result.Diagnostics.GroupBy(x=>x.Path??string.Empty).ToDictionary(g=>g.Key,g=>g.Select(x=>x.Message).ToArray()));var response=EmploymentResponse.From(result.Employment);return Results.Created($"/api/v1/employments/{response.Id}",response);}).RequireAuthorization("Permission:employment.create").WithName("RegisterEmploymentRelationship").Produces<EmploymentResponse>(201).ProducesValidationProblem().Produces(401).Produces(403).Produces(409);
  return endpoints;
 }
}
