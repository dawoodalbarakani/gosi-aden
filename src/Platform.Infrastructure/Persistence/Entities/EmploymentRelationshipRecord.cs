namespace SocialInsurance.Platform.Infrastructure.Persistence.Entities;
public sealed class EmploymentRelationshipRecord {
 public Guid Id {get;set;} public Guid? OrganizationUnitId {get;set;} public Guid InsuredPersonId {get;set;} public Guid EmployerId {get;set;}
 public DateOnly StartDate {get;set;} public DateOnly? EndDate {get;set;}
 public string? JobClassificationCode {get;set;} public string? WorkLocationCode {get;set;}
 public string CoverageStatus {get;set;}="pending_review"; public Guid? CreatedByUserId {get;set;} public DateTimeOffset CreatedAt {get;set;} public DateTimeOffset UpdatedAt {get;set;} public int Version {get;set;}=1;
 public OrganizationUnitRecord? OrganizationUnit {get;set;} public InsuredPersonRecord InsuredPerson {get;set;}=null!; public EmployerRecord Employer {get;set;}=null!;
}