namespace SocialInsurance.Platform.Abstractions.Employers;
public sealed record EmployerIdentifierDraft(string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record EmployerDraft(string EmployerNumber,string LegalName,string? TradingName,string EntityTypeCode,string CountryCode,string JurisdictionCode,DateOnly? RegisteredOn,IReadOnlyCollection<EmployerIdentifierDraft>? Identifiers,Guid? OrganizationUnitId=null);
public sealed record EmployerIdentifierSummary(Guid Id,string IssuingCountryCode,string IdentifierTypeCode,string IdentifierValue,bool IsPrimary);
public sealed record EmployerSummary(Guid Id,string EmployerNumber,string LegalName,string? TradingName,string EntityTypeCode,string CountryCode,string JurisdictionCode,string Status,DateOnly? RegisteredOn,DateTimeOffset CreatedAt,DateTimeOffset UpdatedAt,int Version,IReadOnlyList<EmployerIdentifierSummary> Identifiers);
public sealed record EmployerPage(IReadOnlyList<EmployerSummary> Items,int Page,int PageSize,int TotalCount);
public interface IEmployerRegistryStore {
 Task<EmployerPage> ListAsync(string? search,int page,int pageSize,CancellationToken cancellationToken=default);
 Task<EmployerSummary?> GetAsync(Guid id,CancellationToken cancellationToken=default);
 Task<EmployerSummary> RegisterAsync(EmployerDraft draft,CancellationToken cancellationToken=default);
}
public sealed class EmployerRegistryConflictException(string message):Exception(message);
