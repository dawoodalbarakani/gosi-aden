using System.Text.RegularExpressions;
using SocialInsurance.Platform.Abstractions.Insured;
namespace SocialInsurance.Platform.Application.Insured;
public sealed record InsuredDiagnostic(string Code,string Message,string? Path=null);
public sealed record InsuredRegistrationResult(bool Succeeded,bool Conflict,InsuredPersonSummary? Person,IReadOnlyList<InsuredDiagnostic> Diagnostics);
public sealed class InsuredRegistrationService(IInsuredRegistryStore store) {
 private static readonly Regex CodePattern=new("^[A-Z0-9][A-Z0-9_-]{0,39}$",RegexOptions.CultureInvariant);
 public async Task<InsuredRegistrationResult> RegisterAsync(InsuredPersonDraft draft,CancellationToken cancellationToken=default) {
  ArgumentNullException.ThrowIfNull(draft);var normalized=Normalize(draft);var diagnostics=Validate(normalized);
  if(diagnostics.Count>0)return new(false,false,null,diagnostics);
  try{return new(true,false,await store.RegisterAsync(normalized,cancellationToken),Array.Empty<InsuredDiagnostic>());}
  catch(InsuredRegistryConflictException ex){return new(false,true,null,[new("INSURED_REGISTRY_CONFLICT",ex.Message)]);}
 }
 public Task<InsuredPersonPage> ListAsync(string? search,int page,int pageSize,CancellationToken cancellationToken=default){var value=string.IsNullOrWhiteSpace(search)?null:search.Trim();if(value?.Length>100)value=value[..100];return store.ListAsync(value,Math.Clamp(page,1,1_000_000),Math.Clamp(pageSize,1,100),cancellationToken);}
 public Task<InsuredPersonSummary?> GetAsync(Guid id,CancellationToken cancellationToken=default)=>store.GetAsync(id,cancellationToken);
 private static InsuredPersonDraft Normalize(InsuredPersonDraft d)=>d with {PersonNumber=d.PersonNumber?.Trim()??"",GivenName=d.GivenName?.Trim()??"",FamilyName=d.FamilyName?.Trim()??"",OtherNames=string.IsNullOrWhiteSpace(d.OtherNames)?null:d.OtherNames.Trim(),SexCode=string.IsNullOrWhiteSpace(d.SexCode)?null:d.SexCode.Trim().ToUpperInvariant(),CountryCode=Norm(d.CountryCode),JurisdictionCode=Norm(d.JurisdictionCode),Identifiers=(d.Identifiers??Array.Empty<InsuredIdentifierDraft>()).Select(x=>new InsuredIdentifierDraft(Norm(x.IssuingCountryCode),Norm(x.IdentifierTypeCode),x.IdentifierValue?.Trim()??"",x.IsPrimary)).ToArray()};
 private static List<InsuredDiagnostic> Validate(InsuredPersonDraft d){
  var errors=new List<InsuredDiagnostic>();Required(d.PersonNumber,"personNumber",errors);Required(d.GivenName,"givenName",errors);Required(d.FamilyName,"familyName",errors);Required(d.CountryCode,"countryCode",errors);Required(d.JurisdictionCode,"jurisdictionCode",errors);
  Max(d.PersonNumber,40,"personNumber",errors);Max(d.GivenName,120,"givenName",errors);Max(d.FamilyName,120,"familyName",errors);Max(d.OtherNames,180,"otherNames",errors);Max(d.JurisdictionCode,32,"jurisdictionCode",errors);
  if(d.PersonNumber.Any(char.IsControl))errors.Add(E("INSURED_PERSON_NUMBER_INVALID","Person number cannot contain control characters.","$.personNumber"));
  Country(d.CountryCode,"countryCode",errors);
  if(d.DateOfBirth>DateOnly.FromDateTime(DateTime.UtcNow))errors.Add(E("INSURED_DATE_OF_BIRTH_FUTURE","Date of birth cannot be in the future.","$.dateOfBirth"));
  if(d.SexCode is not null&&!CodePattern.IsMatch(d.SexCode))errors.Add(E("INSURED_SEX_CODE_INVALID","Sex code must be a configured uppercase code.","$.sexCode"));
  var ids=d.Identifiers??Array.Empty<InsuredIdentifierDraft>();if(ids.Count>10)errors.Add(E("INSURED_IDENTIFIERS_LIMIT_EXCEEDED","No more than ten identifiers may be registered at once.","$.identifiers"));
  if(ids.Count(x=>x.IsPrimary)>1)errors.Add(E("INSURED_MULTIPLE_PRIMARY_IDENTIFIERS","Only one identifier may be primary.","$.identifiers"));
  if(ids.GroupBy(x=>(x.IssuingCountryCode,x.IdentifierTypeCode,x.IdentifierValue)).Any(g=>g.Count()>1))errors.Add(E("INSURED_DUPLICATE_IDENTIFIER_IN_REQUEST","The request contains duplicate identifiers.","$.identifiers"));
  for(var i=0;i<ids.Count;i++){var x=ids.ElementAt(i);Required(x.IssuingCountryCode,$"identifiers[{i}].issuingCountryCode",errors);Country(x.IssuingCountryCode,$"identifiers[{i}].issuingCountryCode",errors);if(!CodePattern.IsMatch(x.IdentifierTypeCode))errors.Add(E("INSURED_IDENTIFIER_TYPE_INVALID","Identifier type must be a non-empty uppercase code.",$"$.identifiers[{i}].identifierTypeCode"));Required(x.IdentifierValue,$"identifiers[{i}].identifierValue",errors);Max(x.IdentifierValue,120,$"identifiers[{i}].identifierValue",errors);}
  return errors;
 }
 private static void Country(string v,string p,ICollection<InsuredDiagnostic> e){if(v.Length>0&&(v.Length!=2||v.Any(c=>c<'A'||c>'Z')))e.Add(E("INSURED_COUNTRY_CODE_INVALID","Country code must be two uppercase ASCII letters.",$"$.{p}"));}
 private static void Required(string? v,string p,ICollection<InsuredDiagnostic> e){if(string.IsNullOrWhiteSpace(v))e.Add(E("INSURED_FIELD_REQUIRED",$"A non-empty {p} value is required.",$"$.{p}"));}
 private static void Max(string? v,int n,string p,ICollection<InsuredDiagnostic> e){if(v?.Length>n)e.Add(E("INSURED_FIELD_TOO_LONG",$"{p} cannot exceed {n} characters.",$"$.{p}"));}
 private static string Norm(string? v)=>v?.Trim().ToUpperInvariant()??"";
 private static InsuredDiagnostic E(string c,string m,string? p=null)=>new(c,m,p);
}
