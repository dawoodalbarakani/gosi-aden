using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
namespace SocialInsurance.Platform.Infrastructure.Persistence;
public sealed class EfEmploymentRegistryStore(PlatformDbContext context):IEmploymentRegistryStore {
 public async Task<EmploymentPage> ListAsync(Guid? insuredPersonId,int page,int pageSize,CancellationToken cancellationToken=default){
  var query=context.EmploymentRelationships.AsNoTracking().Include(x=>x.InsuredPerson).Include(x=>x.Employer).AsQueryable();
  if(insuredPersonId.HasValue)query=query.Where(x=>x.InsuredPersonId==insuredPersonId.Value);
  var total=await query.CountAsync(cancellationToken);
  var rows=await query.OrderByDescending(x=>x.StartDate).ThenBy(x=>x.Id).Skip((page-1)*pageSize).Take(pageSize).ToListAsync(cancellationToken);
  var results=new List<EmploymentSummary>();
  foreach(var row in rows){
   var overlaps=await context.EmploymentRelationships.AsNoTracking().AnyAsync(x=>x.Id!=row.Id&&x.InsuredPersonId==row.InsuredPersonId&&x.StartDate<=(row.EndDate??DateOnly.MaxValue)&&(x.EndDate??DateOnly.MaxValue)>=row.StartDate,cancellationToken);
   results.Add(Map(row,overlaps));
  }
  return new(results,page,pageSize,total);
 }
 public async Task<EmploymentSummary> RegisterAsync(EmploymentDraft draft,CancellationToken cancellationToken=default){
  var person=await context.InsuredPeople.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==draft.InsuredPersonId,cancellationToken)??throw new EmploymentRegistryConflictException("Insured person was not found.");
  var employer=await context.Employers.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==draft.EmployerId,cancellationToken)??throw new EmploymentRegistryConflictException("Employer was not found.");
  var overlap=await context.EmploymentRelationships.AsNoTracking().AnyAsync(x=>x.InsuredPersonId==draft.InsuredPersonId&&x.StartDate<=(draft.EndDate??DateOnly.MaxValue)&&(x.EndDate??DateOnly.MaxValue)>=draft.StartDate,cancellationToken);
  var now=DateTimeOffset.UtcNow;
  var row=new EmploymentRelationshipRecord{Id=Guid.NewGuid(),CreatedByUserId=draft.CreatedByUserId,InsuredPersonId=draft.InsuredPersonId,EmployerId=draft.EmployerId,StartDate=draft.StartDate,EndDate=draft.EndDate,JobClassificationCode=draft.JobClassificationCode,WorkLocationCode=draft.WorkLocationCode,CoverageStatus="pending_review",CreatedAt=now,UpdatedAt=now,Version=1};
  context.EmploymentRelationships.Add(row);if(draft.CreatedByUserId is Guid actorId && actorId!=Guid.Empty)context.EmploymentLifecycleEvents.Add(new EmploymentLifecycleEventRecord{Id=Guid.NewGuid(),EmploymentRelationshipId=row.Id,Action="registered",PreviousStatus="",NewStatus="pending_review",ActorUserId=actorId,OccurredAt=now,CorrelationId=draft.CorrelationId,ResultingVersion=1});await context.SaveChangesAsync(cancellationToken);
  row.InsuredPerson=person;row.Employer=employer;return Map(row,overlap);
 }
 private static EmploymentSummary Map(EmploymentRelationshipRecord x,bool overlap)=>new(x.Id,x.InsuredPersonId,x.InsuredPerson.PersonNumber,$"{x.InsuredPerson.GivenName} {x.InsuredPerson.FamilyName}",x.EmployerId,x.Employer.EmployerNumber,x.Employer.LegalName,x.StartDate,x.EndDate,x.JobClassificationCode,x.WorkLocationCode,x.CoverageStatus,x.CreatedAt,x.Version,overlap);
}