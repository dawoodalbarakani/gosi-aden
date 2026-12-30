namespace SocialInsurance.Platform.Abstractions.Employment;
public sealed record EmploymentLifecycleCommand(Guid EmploymentId,string Action,int ExpectedVersion,DateOnly? EndDate=null,string? ReasonCode=null,string? Notes=null,Guid ActorUserId=default,string? CorrelationId=null);
public interface IEmploymentLifecycleStore { Task<EmploymentSummary?> TransitionAsync(EmploymentLifecycleCommand command,CancellationToken cancellationToken=default); }
