namespace SocialInsurance.Platform.Abstractions.Employment;
public sealed record EmploymentDraft(Guid InsuredPersonId,Guid EmployerId,DateOnly StartDate,DateOnly? EndDate,string? JobClassificationCode,string? WorkLocationCode,Guid CreatedByUserId,string? CorrelationId=null,Guid? OrganizationUnitId=null);
public sealed record EmploymentSummary(Guid Id,Guid InsuredPersonId,string PersonNumber,string InsuredPersonName,Guid EmployerId,string EmployerNumber,string EmployerName,DateOnly StartDate,DateOnly? EndDate,string? JobClassificationCode,string? WorkLocationCode,string CoverageStatus,DateTimeOffset CreatedAt,int Version,bool HasOverlappingEmployment);
public sealed record EmploymentPage(IReadOnlyList<EmploymentSummary> Items,int Page,int PageSize,int TotalCount);
public interface IEmploymentRegistryStore {
 Task<EmploymentPage> ListAsync(Guid? insuredPersonId,int page,int pageSize,CancellationToken cancellationToken=default);
 Task<EmploymentSummary> RegisterAsync(EmploymentDraft draft,CancellationToken cancellationToken=default);
}
public sealed class EmploymentRegistryConflictException(string message):Exception(message);
