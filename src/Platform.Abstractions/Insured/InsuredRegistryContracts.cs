namespace SocialInsurance.Platform.Abstractions.Insured;
public sealed record InsuredIdentifierDraft(string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record InsuredPersonDraft(string PersonNumber,string GivenName,string FamilyName,string? OtherNames,DateOnly? DateOfBirth,string? SexCode,string CountryCode,string JurisdictionCode,IReadOnlyCollection<InsuredIdentifierDraft>? Identifiers,Guid? OrganizationUnitId=null);
public sealed record InsuredIdentifierSummary(Guid Id,string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record InsuredPersonSummary(Guid Id,string PersonNumber,string GivenName,string FamilyName,string? OtherNames,DateOnly? DateOfBirth,string? SexCode,string CountryCode,string JurisdictionCode,string Status,DateTimeOffset CreatedAt,DateTimeOffset UpdatedAt,int Version,IReadOnlyList<InsuredIdentifierSummary> Identifiers);
public sealed record InsuredPersonPage(IReadOnlyList<InsuredPersonSummary> Items,int Page,int PageSize,int TotalCount);
public interface IInsuredRegistryStore {
 Task<InsuredPersonPage> ListAsync(string? search,int page,int pageSize,CancellationToken cancellationToken=default);
 Task<InsuredPersonSummary?> GetAsync(Guid id,CancellationToken cancellationToken=default);
 Task<InsuredPersonSummary> RegisterAsync(InsuredPersonDraft draft,CancellationToken cancellationToken=default);
}
public sealed class InsuredRegistryConflictException(string message):Exception(message);
