using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using SocialInsurance.Platform.Infrastructure.Authorization;
namespace SocialInsurance.Platform.Infrastructure.Persistence;
public sealed class EfEmploymentLifecycleStore(PlatformDbContext context,IOrganizationScopeAccessor scopes):IEmploymentLifecycleStore {
 public async Task<EmploymentSummary?> TransitionAsync(EmploymentLifecycleCommand command,CancellationToken cancellationToken=default){
  var isVisible = await context.EmploymentRelationships.AsNoTracking()
   .WithinOrganizationScope(context, scopes.Grants)
   .AnyAsync(x => x.Id == command.EmploymentId, cancellationToken);
  if (!isVisible) return null;

  // Perform the authorization predicate first, then load the tracked aggregate by key for mutation.
  var row=await context.EmploymentRelationships.Include(x=>x.InsuredPerson).Include(x=>x.Employer)
   .SingleOrDefaultAsync(x=>x.Id==command.EmploymentId,cancellationToken);
  if(row is null||row.Version!=command.ExpectedVersion)return null;
  if(command.ActorUserId==Guid.Empty)throw new EmploymentRegistryConflictException("A verified local actor is required for lifecycle changes.");
  if(command.Action=="approve"&&(row.CreatedByUserId is null||row.CreatedByUserId==command.ActorUserId))throw new EmploymentRegistryConflictException("Approval requires a different local user from the registering user; legacy records without creator attribution must be reviewed through a controlled migration.");
  var previousStatus=row.CoverageStatus;
  var next=command.Action switch {
   "approve" when row.CoverageStatus=="pending_review"=>"active",
   "reject" when row.CoverageStatus=="pending_review"=>"rejected",
   "suspend" when row.CoverageStatus=="active"=>"suspended",
   "reactivate" when row.CoverageStatus=="suspended"=>"active",
   "end" when (row.CoverageStatus=="active"||row.CoverageStatus=="suspended") && command.EndDate>=row.StartDate && (row.EndDate is null || command.EndDate<=row.EndDate)=>"ended",
   "end" when (row.CoverageStatus=="active"||row.CoverageStatus=="suspended") && command.EndDate<row.StartDate=>"invalid_end_date",
   _=>null
  };
  if(next is null)throw new EmploymentRegistryConflictException("The requested action is not allowed from the current coverage status.");
  if(next=="invalid_end_date")throw new EmploymentRegistryConflictException("End date cannot precede service start or extend beyond an existing end date.");
  row.CoverageStatus=next;if(command.Action=="end")row.EndDate=command.EndDate;
  row.UpdatedAt=DateTimeOffset.UtcNow;row.Version++;
  context.EmploymentLifecycleEvents.Add(new EmploymentLifecycleEventRecord{Id=Guid.NewGuid(),EmploymentRelationshipId=row.Id,Action=command.Action,PreviousStatus=previousStatus,NewStatus=row.CoverageStatus,EndDate=row.EndDate,ActorUserId=command.ActorUserId,OccurredAt=row.UpdatedAt,ReasonCode=command.ReasonCode,Notes=command.Notes,CorrelationId=command.CorrelationId,ResultingVersion=row.Version});
  context.Entry(row).Property(x=>x.Version).OriginalValue=command.ExpectedVersion;
  try{await context.SaveChangesAsync(cancellationToken);}catch(DbUpdateConcurrencyException){return null;}
  return new EmploymentSummary(row.Id,row.InsuredPersonId,row.InsuredPerson.PersonNumber,row.InsuredPerson.GivenName+" "+row.InsuredPerson.FamilyName,row.EmployerId,row.Employer.EmployerNumber,row.Employer.LegalName,row.StartDate,row.EndDate,row.JobClassificationCode,row.WorkLocationCode,row.CoverageStatus,row.CreatedAt,row.Version,false);
 }
}
