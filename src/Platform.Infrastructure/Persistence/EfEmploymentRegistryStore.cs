using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using SocialInsurance.Platform.Infrastructure.Authorization;
namespace SocialInsurance.Platform.Infrastructure.Persistence;
public sealed class EfEmploymentRegistryStore(PlatformDbContext context,IOrganizationScopeAccessor scopes):IEmploymentRegistryStore {
 public async Task<EmploymentPage> ListAsync(Guid? insuredPersonId,int page,int pageSize,CancellationToken cancellationToken=default){
  var query=context.EmploymentRelationships.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).Include(x=>x.InsuredPerson).Include(x=>x.Employer).AsQueryable();
  if(insuredPersonId.HasValue)query=query.Where(x=>x.InsuredPersonId==insuredPersonId.Value);
  var total=await query.CountAsync(cancellationToken);
  var rows=await query.OrderByDescending(x=>x.StartDate).ThenBy(x=>x.Id).Skip((page-1)*pageSize).Take(pageSize).ToListAsync(cancellationToken);
  var results=new List<EmploymentSummary>();
  foreach(var row in rows){
   var overlaps=await context.EmploymentRelationships.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).AnyAsync(x=>x.Id!=row.Id&&x.InsuredPersonId==row.InsuredPersonId&&x.StartDate<=(row.EndDate??DateOnly.MaxValue)&&(x.EndDate??DateOnly.MaxValue)>=row.StartDate,cancellationToken);
   results.Add(Map(row,overlaps));
  }
  return new(results,page,pageSize,total);
 }
 public async Task<EmploymentSummary> RegisterAsync(EmploymentDraft draft,CancellationToken cancellationToken=default){
  if(draft.OrganizationUnitId is not Guid organizationUnitId || !await context.CanAccessUnitAsync(organizationUnitId,scopes.ScopeIds,cancellationToken))throw new EmploymentRegistryConflictException("A valid organization unit within the caller scope is required.");
  var unitExists=await context.OrganizationUnits.AsNoTracking().AnyAsync(x=>x.Id==organizationUnitId&&x.Status=="active"&&x.EffectiveFrom<=draft.StartDate&&(x.EffectiveTo==null||x.EffectiveTo>=draft.StartDate),cancellationToken);if(!unitExists)throw new EmploymentRegistryConflictException("The organization unit is inactive or outside its effective date range.");
  var person=await context.InsuredPeople.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).SingleOrDefaultAsync(x=>x.Id==draft.InsuredPersonId,cancellationToken)??throw new EmploymentRegistryConflictException("Insured person was not found.");
  var employer=await context.Employers.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).SingleOrDefaultAsync(x=>x.Id==draft.EmployerId,cancellationToken)??throw new EmploymentRegistryConflictException("Employer was not found.");
  var overlap=await context.EmploymentRelationships.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).AnyAsync(x=>x.InsuredPersonId==draft.InsuredPersonId&&x.StartDate<=(draft.EndDate??DateOnly.MaxValue)&&(x.EndDate??DateOnly.MaxValue)>=draft.StartDate,cancellationToken);
  var now=DateTimeOffset.UtcNow;
  var row=new EmploymentRelationshipRecord{Id=Guid.NewGuid(),OrganizationUnitId=organizationUnitId,CreatedByUserId=draft.CreatedByUserId,InsuredPersonId=draft.InsuredPersonId,EmployerId=draft.EmployerId,StartDate=draft.StartDate,EndDate=draft.EndDate,JobClassificationCode=draft.JobClassificationCode,WorkLocationCode=draft.WorkLocationCode,CoverageStatus="pending_review",CreatedAt=now,UpdatedAt=now,Version=1};
  context.EmploymentRelationships.Add(row);context.EmploymentLifecycleEvents.Add(new EmploymentLifecycleEventRecord{Id=Guid.NewGuid(),EmploymentRelationshipId=row.Id,Action="registered",PreviousStatus="",NewStatus="pending_review",ActorUserId=draft.CreatedByUserId,OccurredAt=now,CorrelationId=draft.CorrelationId,ResultingVersion=1});await context.SaveChangesAsync(cancellationToken);
  return new EmploymentSummary(row.Id,row.InsuredPersonId,person.PersonNumber,$"{person.GivenName} {person.FamilyName}",row.EmployerId,employer.EmployerNumber,employer.LegalName,row.StartDate,row.EndDate,row.JobClassificationCode,row.WorkLocationCode,row.CoverageStatus,row.CreatedAt,row.Version,overlap);
 }
 private static EmploymentSummary Map(EmploymentRelationshipRecord x,bool overlap)=>new(x.Id,x.InsuredPersonId,x.InsuredPerson.PersonNumber,$"{x.InsuredPerson.GivenName} {x.InsuredPerson.FamilyName}",x.EmployerId,x.Employer.EmployerNumber,x.Employer.LegalName,x.StartDate,x.EndDate,x.JobClassificationCode,x.WorkLocationCode,x.CoverageStatus,x.CreatedAt,x.Version,overlap);
}