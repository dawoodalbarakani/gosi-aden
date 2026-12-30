using SocialInsurance.Platform.Abstractions.Employment;
namespace SocialInsurance.Platform.Application.Employment;
public sealed record EmploymentDiagnostic(string Code,string Message,string? Path=null);
public sealed record EmploymentRegistrationResult(bool Succeeded,bool Conflict,EmploymentSummary? Employment,IReadOnlyList<EmploymentDiagnostic> Diagnostics);
public sealed class EmploymentRegistrationService(IEmploymentRegistryStore store) {
 public async Task<EmploymentRegistrationResult> RegisterAsync(EmploymentDraft draft,CancellationToken cancellationToken=default) {
  var errors=new List<EmploymentDiagnostic>();
  if(draft.CreatedByUserId==Guid.Empty)errors.Add(new("EMPLOYMENT_CREATOR_REQUIRED","A verified local creator is required.","$.createdByUserId"));
  if(draft.InsuredPersonId==Guid.Empty)errors.Add(new("EMPLOYMENT_PERSON_REQUIRED","An insured person is required.","$.insuredPersonId"));
  if(draft.EmployerId==Guid.Empty)errors.Add(new("EMPLOYMENT_EMPLOYER_REQUIRED","An employer is required.","$.employerId"));
  if(draft.EndDate is not null&&draft.EndDate<draft.StartDate)errors.Add(new("EMPLOYMENT_DATE_RANGE_INVALID","End date cannot precede start date.","$.endDate"));
  if(draft.JobClassificationCode?.Length>40)errors.Add(new("EMPLOYMENT_JOB_CODE_TOO_LONG","Job classification code cannot exceed 40 characters.","$.jobClassificationCode"));
  if(draft.WorkLocationCode?.Length>40)errors.Add(new("EMPLOYMENT_LOCATION_CODE_TOO_LONG","Work location code cannot exceed 40 characters.","$.workLocationCode"));
  if(errors.Count>0)return new(false,false,null,errors);
  try{return new(true,false,await store.RegisterAsync(draft with {JobClassificationCode=Normalize(draft.JobClassificationCode),WorkLocationCode=Normalize(draft.WorkLocationCode)},cancellationToken),Array.Empty<EmploymentDiagnostic>());}
  catch(EmploymentRegistryConflictException ex){return new(false,true,null,[new("EMPLOYMENT_REGISTRY_CONFLICT",ex.Message)]);}
 }
 public Task<EmploymentPage> ListAsync(Guid? insuredPersonId,int page,int pageSize,CancellationToken cancellationToken=default)=>store.ListAsync(insuredPersonId,Math.Clamp(page,1,1000000),Math.Clamp(pageSize,1,100),cancellationToken);
 private static string? Normalize(string? value)=>string.IsNullOrWhiteSpace(value)?null:value.Trim().ToUpperInvariant();
}