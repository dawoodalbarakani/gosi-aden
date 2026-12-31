using SocialInsurance.Platform.Abstractions.Employers;
namespace SocialInsurance.Platform.Api.Contracts;
public sealed record RegisterEmployerIdentifierRequest(string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record RegisterEmployerRequest(string EmployerNumber,string LegalName,string? TradingName,string EntityTypeCode,string CountryCode,string JurisdictionCode,DateOnly? RegisteredOn,IReadOnlyList<RegisterEmployerIdentifierRequest>? Identifiers,Guid? OrganizationUnitId=null);
public sealed record EmployerIdentifierResponse(Guid Id,string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record EmployerResponse(Guid Id,string EmployerNumber,string LegalName,string? TradingName,string EntityTypeCode,string CountryCode,string JurisdictionCode,string Status,DateOnly? RegisteredOn,DateTimeOffset CreatedAt,DateTimeOffset UpdatedAt,int Version,IReadOnlyList<EmployerIdentifierResponse> Identifiers) {
 public static EmployerResponse From(EmployerSummary e)=>new(e.Id,e.EmployerNumber,e.LegalName,e.TradingName,e.EntityTypeCode,e.CountryCode,e.JurisdictionCode,e.Status,e.RegisteredOn,e.CreatedAt,e.UpdatedAt,e.Version,e.Identifiers.Select(i=>new EmployerIdentifierResponse(i.Id,i.IssuingCountryCode,i.IdentifierTypeCode,i.IdentifierValue,i.IsPrimary)).ToArray());
}
public sealed record EmployerListResponse(IReadOnlyList<EmployerResponse> Items,int Page,int PageSize,int TotalCount);
public sealed record EmployerApiError(string Code,string Message);
