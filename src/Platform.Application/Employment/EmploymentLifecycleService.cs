using SocialInsurance.Platform.Abstractions.Employment;
namespace SocialInsurance.Platform.Application.Employment;
public sealed record EmploymentLifecycleResult(bool Succeeded,bool Conflict,EmploymentSummary? Employment,string? ErrorCode,string? ErrorMessage);
public sealed class EmploymentLifecycleService(IEmploymentLifecycleStore store) {
 public async Task<EmploymentLifecycleResult> ExecuteAsync(EmploymentLifecycleCommand command,CancellationToken cancellationToken=default) {
  if(command.EmploymentId==Guid.Empty)return Fail("EMPLOYMENT_ID_REQUIRED","Employment relationship id is required.");
  if(command.ExpectedVersion<1)return Fail("EMPLOYMENT_VERSION_REQUIRED","A positive expected version is required.");
  if(command.ActorUserId==Guid.Empty)return Fail("EMPLOYMENT_ACTOR_REQUIRED","A verified local actor is required.");
  var action=(command.Action??string.Empty).Trim().ToLowerInvariant();
  if(action is not ("approve" or "reject" or "suspend" or "reactivate" or "end"))return Fail("EMPLOYMENT_ACTION_INVALID","Supported actions are approve, reject, suspend, reactivate and end.");
  if(action=="reject"&&string.IsNullOrWhiteSpace(command.ReasonCode))return Fail("EMPLOYMENT_REJECTION_REASON_REQUIRED","A reason code is required to reject a pending relationship.");
  if(action=="end"&&command.EndDate is null)return Fail("EMPLOYMENT_END_DATE_REQUIRED","An end date is required.");
  if(action!="end"&&command.EndDate is not null)return Fail("EMPLOYMENT_END_DATE_NOT_ALLOWED","An end date is accepted only for the end action.");
  if(command.ReasonCode?.Length>64)return Fail("EMPLOYMENT_REASON_CODE_TOO_LONG","Reason code cannot exceed 64 characters.");
  if(command.Notes?.Length>1000)return Fail("EMPLOYMENT_NOTES_TOO_LONG","Notes cannot exceed 1000 characters.");
  try {var updated=await store.TransitionAsync(command with {Action=action,ReasonCode=Normalize(command.ReasonCode),Notes=Normalize(command.Notes),CorrelationId=Normalize(command.CorrelationId)},cancellationToken);return updated is null?new(false,true,null,"EMPLOYMENT_NOT_FOUND_OR_VERSION_CONFLICT","The relationship was not found or has changed. Reload it and retry."):new(true,false,updated,null,null);}
  catch(EmploymentRegistryConflictException ex){return new(false,true,null,"EMPLOYMENT_LIFECYCLE_CONFLICT",ex.Message);}
 }
 private static EmploymentLifecycleResult Fail(string code,string message)=>new(false,false,null,code,message);
 private static string? Normalize(string? value)=>string.IsNullOrWhiteSpace(value)?null:value.Trim();
}
