using SocialInsurance.Platform.Abstractions.Insured;
namespace SocialInsurance.Platform.Api.Contracts;
public sealed record RegisterInsuredIdentifierRequest(string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record RegisterInsuredPersonRequest(string PersonNumber,string GivenName,string FamilyName,string? OtherNames,DateOnly? DateOfBirth,string? SexCode,string CountryCode,string JurisdictionCode,IReadOnlyList<RegisterInsuredIdentifierRequest>? Identifiers,Guid? OrganizationUnitId=null);
public sealed record InsuredIdentifierResponse(Guid Id,string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record InsuredPersonResponse(Guid Id,string PersonNumber,string GivenName,string FamilyName,string? OtherNames,DateOnly? DateOfBirth,string? SexCode,string CountryCode,string JurisdictionCode,string Status,DateTimeOffset CreatedAt,DateTimeOffset UpdatedAt,int Version,IReadOnlyList<InsuredIdentifierResponse> Identifiers){
 public static InsuredPersonResponse From(InsuredPersonSummary p)=>new(p.Id,p.PersonNumber,p.GivenName,p.FamilyName,p.OtherNames,p.DateOfBirth,p.SexCode,p.CountryCode,p.JurisdictionCode,p.Status,p.CreatedAt,p.UpdatedAt,p.Version,p.Identifiers.Select(x=>new InsuredIdentifierResponse(x.Id,x.IssuingCountryCode,x.IdentifierTypeCode,x.IdentifierValue,x.IsPrimary)).ToArray());
}
public sealed record InsuredPersonListResponse(IReadOnlyList<InsuredPersonResponse> Items,int Page,int PageSize,int TotalCount);
