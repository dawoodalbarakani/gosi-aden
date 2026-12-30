namespace SocialInsurance.Platform.Infrastructure.Persistence.Entities;
public sealed class EmployerRecord {
 public Guid Id {get;set;} public Guid? OrganizationUnitId {get;set;} public OrganizationUnitRecord? OrganizationUnit {get;set;} public string EmployerNumber {get;set;}=string.Empty; public string LegalName {get;set;}=string.Empty; public string? TradingName {get;set;}
 public string EntityTypeCode {get;set;}=string.Empty; public string CountryCode {get;set;}=string.Empty; public string JurisdictionCode {get;set;}=string.Empty;
 public string Status {get;set;}="pending_review"; public DateOnly? RegisteredOn {get;set;} public DateTimeOffset CreatedAt {get;set;} public DateTimeOffset UpdatedAt {get;set;}
 public int Version {get;set;}=1; public ICollection<EmployerIdentifierRecord> Identifiers {get;set;}=new List<EmployerIdentifierRecord>();
}
public sealed class EmployerIdentifierRecord {
 public Guid Id {get;set;} public Guid EmployerId {get;set;} public string IssuingCountryCode {get;set;}=string.Empty; public string IdentifierTypeCode {get;set;}=string.Empty;
 public string IdentifierValue {get;set;}=string.Empty; public bool IsPrimary {get;set;} public DateTimeOffset CreatedAt {get;set;} public EmployerRecord Employer {get;set;}=null!;
}
