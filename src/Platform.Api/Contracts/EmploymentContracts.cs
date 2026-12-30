using SocialInsurance.Platform.Abstractions.Employment;
namespace SocialInsurance.Platform.Api.Contracts;
public sealed record RegisterEmploymentRequest(Guid InsuredPersonId,Guid EmployerId,DateOnly StartDate,DateOnly? EndDate,string? JobClassificationCode,string? WorkLocationCode,Guid? OrganizationUnitId=null);
public sealed record EmploymentResponse(Guid Id,Guid InsuredPersonId,string PersonNumber,string InsuredPersonName,Guid EmployerId,string EmployerNumber,string EmployerName,DateOnly StartDate,DateOnly? EndDate,string? JobClassificationCode,string? WorkLocationCode,string CoverageStatus,DateTimeOffset CreatedAt,int Version,bool HasOverlappingEmployment) {
 public static EmploymentResponse From(EmploymentSummary x)=>new(x.Id,x.InsuredPersonId,x.PersonNumber,x.InsuredPersonName,x.EmployerId,x.EmployerNumber,x.EmployerName,x.StartDate,x.EndDate,x.JobClassificationCode,x.WorkLocationCode,x.CoverageStatus,x.CreatedAt,x.Version,x.HasOverlappingEmployment);
}
public sealed record EmploymentListResponse(IReadOnlyList<EmploymentResponse> Items,int Page,int PageSize,int TotalCount);
