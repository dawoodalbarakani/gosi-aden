namespace SocialInsurance.Platform.Infrastructure.Persistence.Entities;
public sealed class InsuredPersonRecord {
 public Guid Id {get;set;} public Guid? OrganizationUnitId {get;set;} public OrganizationUnitRecord? OrganizationUnit {get;set;} public string PersonNumber {get;set;}=string.Empty; public string GivenName {get;set;}=string.Empty; public string FamilyName {get;set;}=string.Empty; public string? OtherNames {get;set;}
 public DateOnly? DateOfBirth {get;set;} public string? SexCode {get;set;} public string CountryCode {get;set;}=string.Empty; public string JurisdictionCode {get;set;}=string.Empty;
 public string Status {get;set;}="pending_review"; public DateTimeOffset CreatedAt {get;set;} public DateTimeOffset UpdatedAt {get;set;} public int Version {get;set;}=1;
 public ICollection<InsuredIdentifierRecord> Identifiers {get;set;}=new List<InsuredIdentifierRecord>();
}
public sealed class InsuredIdentifierRecord {
 public Guid Id {get;set;} public Guid InsuredPersonId {get;set;} public string IssuingCountryCode {get;set;}=string.Empty; public string IdentifierTypeCode {get;set;}=string.Empty;
 public string IdentifierValue {get;set;}=string.Empty; public bool IsPrimary {get;set;} public DateTimeOffset CreatedAt {get;set;} public InsuredPersonRecord InsuredPerson {get;set;}=null!;
}
