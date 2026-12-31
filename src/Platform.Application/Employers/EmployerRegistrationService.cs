using System.Text.RegularExpressions;
using SocialInsurance.Platform.Abstractions.Employers;
namespace SocialInsurance.Platform.Application.Employers;
public sealed record EmployerDiagnostic(string Code,string Message,string? Path=null);
public sealed record EmployerRegistrationResult(bool Succeeded,bool Conflict,EmployerSummary? Employer,IReadOnlyList<EmployerDiagnostic> Diagnostics);
public sealed class EmployerRegistrationService(IEmployerRegistryStore store) {
 private static readonly Regex CodePattern=new("^[A-Z0-9][A-Z0-9_-]{0,39}$",RegexOptions.CultureInvariant);
 public async Task<EmployerRegistrationResult> RegisterAsync(EmployerDraft draft,CancellationToken cancellationToken=default) {
  ArgumentNullException.ThrowIfNull(draft);
  var normalized=Normalize(draft); var diagnostics=Validate(normalized);
  if(diagnostics.Count>0)return new(false,false,null,diagnostics);
  try { var employer=await store.RegisterAsync(normalized,cancellationToken); return new(true,false,employer,Array.Empty<EmployerDiagnostic>()); }
  catch(EmployerRegistryConflictException exception) { return new(false,true,null,[new("EMPLOYER_REGISTRY_CONFLICT",exception.Message)]); }
 }
 public Task<EmployerPage> ListAsync(string? search,int page,int pageSize,CancellationToken cancellationToken=default) {
  var safeSearch=string.IsNullOrWhiteSpace(search)?null:search.Trim();
  if(safeSearch?.Length>100)safeSearch=safeSearch[..100];
  return store.ListAsync(safeSearch,Math.Clamp(page,1,1_000_000),Math.Clamp(pageSize,1,100),cancellationToken);
 }
 public Task<EmployerSummary?> GetAsync(Guid id,CancellationToken cancellationToken=default)=>store.GetAsync(id,cancellationToken);
 private static EmployerDraft Normalize(EmployerDraft draft) {
  var identifiers=(draft.Identifiers??Array.Empty<EmployerIdentifierDraft>()).Select(x=>new EmployerIdentifierDraft(Norm(x.IssuingCountryCode),Norm(x.IdentifierTypeCode),x.IdentifierValue?.Trim()??string.Empty,x.IsPrimary)).ToArray();
  return draft with { EmployerNumber=draft.EmployerNumber?.Trim()??string.Empty,LegalName=draft.LegalName?.Trim()??string.Empty,TradingName=string.IsNullOrWhiteSpace(draft.TradingName)?null:draft.TradingName.Trim(),EntityTypeCode=Norm(draft.EntityTypeCode),CountryCode=Norm(draft.CountryCode),JurisdictionCode=Norm(draft.JurisdictionCode),Identifiers=identifiers };
 }
 private static List<EmployerDiagnostic> Validate(EmployerDraft d) {
  var errors=new List<EmployerDiagnostic>();
  Required(d.EmployerNumber,"employerNumber",errors); Required(d.LegalName,"legalName",errors); Required(d.EntityTypeCode,"entityTypeCode",errors); Required(d.CountryCode,"countryCode",errors); Required(d.JurisdictionCode,"jurisdictionCode",errors);
  Max(d.EmployerNumber,40,"employerNumber",errors); Max(d.LegalName,250,"legalName",errors); Max(d.TradingName,250,"tradingName",errors); Max(d.JurisdictionCode,32,"jurisdictionCode",errors);
  if(d.EmployerNumber.Any(char.IsControl))errors.Add(E("EMPLOYER_NUMBER_INVALID","Employer number cannot contain control characters.","$.employerNumber"));
  if(d.EntityTypeCode.Length>0&&!CodePattern.IsMatch(d.EntityTypeCode))errors.Add(E("EMPLOYER_ENTITY_TYPE_INVALID","Entity type code must use uppercase letters, digits, underscores or hyphens.","$.entityTypeCode"));
  Country(d.CountryCode,"countryCode",errors);
  var ids=d.Identifiers??Array.Empty<EmployerIdentifierDraft>();
  if(ids.Count>10)errors.Add(E("EMPLOYER_IDENTIFIERS_LIMIT_EXCEEDED","No more than ten identifiers may be registered at once.","$.identifiers"));
  if(ids.Count(x=>x.IsPrimary)>1)errors.Add(E("EMPLOYER_MULTIPLE_PRIMARY_IDENTIFIERS","Only one identifier may be primary.","$.identifiers"));
  if(ids.GroupBy(x=>(x.IssuingCountryCode,x.IdentifierTypeCode,x.IdentifierValue)).Any(g=>g.Count()>1))errors.Add(E("EMPLOYER_DUPLICATE_IDENTIFIER_IN_REQUEST","The request contains duplicate identifiers.","$.identifiers"));
  for(var i=0;i<ids.Count;i++){var x=ids.ElementAt(i);Required(x.IssuingCountryCode,$"identifiers[{i}].issuingCountryCode",errors);Country(x.IssuingCountryCode,$"identifiers[{i}].issuingCountryCode",errors);if(!CodePattern.IsMatch(x.IdentifierTypeCode))errors.Add(E("EMPLOYER_IDENTIFIER_TYPE_INVALID","Identifier type must be a non-empty uppercase code.",$"$.identifiers[{i}].identifierTypeCode"));Required(x.IdentifierValue,$"identifiers[{i}].identifierValue",errors);Max(x.IdentifierValue,120,$"identifiers[{i}].identifierValue",errors);}
  return errors;
 }
 private static void Country(string value,string path,ICollection<EmployerDiagnostic> errors){if(value.Length>0&&(value.Length!=2||value.Any(c=>c<'A'||c>'Z')))errors.Add(E("EMPLOYER_COUNTRY_CODE_INVALID","Country code must be two uppercase ASCII letters.",$"$.{path}"));}
 private static void Required(string? value,string path,ICollection<EmployerDiagnostic> errors){if(string.IsNullOrWhiteSpace(value))errors.Add(E("EMPLOYER_FIELD_REQUIRED",$"A non-empty {path} value is required.",$"$.{path}"));}
 private static void Max(string? value,int length,string path,ICollection<EmployerDiagnostic> errors){if(value?.Length>length)errors.Add(E("EMPLOYER_FIELD_TOO_LONG",$"{path} cannot exceed {length} characters.",$"$.{path}"));}
 private static string Norm(string? value)=>value?.Trim().ToUpperInvariant()??string.Empty;
 private static EmployerDiagnostic E(string code,string message,string? path=null)=>new(code,message,path);
}
