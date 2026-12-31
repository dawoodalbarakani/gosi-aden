using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Application.Employment;
using SocialInsurance.Platform.Infrastructure.Authorization;
namespace SocialInsurance.Platform.Api.Employment;
public static class EmploymentLifecycleEndpoints {
 public static IEndpointRouteBuilder MapEmploymentLifecycleEndpoints(this IEndpointRouteBuilder endpoints){
  endpoints.MapPost("/api/v1/employments/{id:guid}/lifecycle",async(Guid id,EmploymentLifecycleRequest request,HttpContext context,EmploymentLifecycleService service,CancellationToken ct)=>{
   if(!Guid.TryParse(context.User.FindFirst(IdentityClaimTypes.LocalUserId)?.Value,out var actorId))return Results.Forbid();
   var result=await service.ExecuteAsync(new EmploymentLifecycleCommand(id,request.Action,request.ExpectedVersion,request.EndDate,request.ReasonCode,request.Notes,actorId,context.TraceIdentifier),ct);
   if(result.Conflict)return Results.Conflict(new EmployerApiError(result.ErrorCode??"EMPLOYMENT_LIFECYCLE_CONFLICT",result.ErrorMessage??"Lifecycle transition conflict."));
   if(!result.Succeeded||result.Employment is null)return Results.ValidationProblem(new Dictionary<string,string[]>{{"lifecycle",[result.ErrorMessage??"Invalid lifecycle request."]}});
   return Results.Ok(EmploymentLifecycleResponse.From(result.Employment));
  }).RequireAuthorization("Permission:employment.manage").WithName("TransitionEmploymentLifecycle").WithTags("Employment and coverage").Produces<EmploymentLifecycleResponse>(200).ProducesValidationProblem().Produces(401).Produces(403).Produces(409);
  return endpoints;
 }
}
