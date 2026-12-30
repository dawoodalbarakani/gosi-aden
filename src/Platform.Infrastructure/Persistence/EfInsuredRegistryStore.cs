using Microsoft.EntityFrameworkCore;
using Npgsql;
using SocialInsurance.Platform.Abstractions.Insured;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using SocialInsurance.Platform.Infrastructure.Authorization;
namespace SocialInsurance.Platform.Infrastructure.Persistence;
public sealed class EfInsuredRegistryStore(PlatformDbContext context,IOrganizationScopeAccessor scopes):IInsuredRegistryStore {
 public async Task<InsuredPersonPage> ListAsync(string? search,int page,int pageSize,CancellationToken cancellationToken=default){
  var query=context.InsuredPeople.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).AsQueryable();
  if(!string.IsNullOrWhiteSpace(search)){var escaped=search.Trim().Replace("\\","\\\\",StringComparison.Ordinal).Replace("%","\\%",StringComparison.Ordinal).Replace("_","\\_",StringComparison.Ordinal);var pattern=$"%{escaped}%";query=query.Where(x=>EF.Functions.ILike(x.PersonNumber,pattern)||EF.Functions.ILike(x.GivenName,pattern)||EF.Functions.ILike(x.FamilyName,pattern)||(x.OtherNames!=null&&EF.Functions.ILike(x.OtherNames,pattern)));}
  var total=await query.CountAsync(cancellationToken);var rows=await query.Include(x=>x.Identifiers).OrderBy(x=>x.PersonNumber).ThenBy(x=>x.Id).Skip((page-1)*pageSize).Take(pageSize).ToListAsync(cancellationToken);return new(rows.Select(Map).ToArray(),page,pageSize,total);
 }
 public async Task<InsuredPersonSummary?> GetAsync(Guid id,CancellationToken cancellationToken=default){var row=await context.InsuredPeople.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).Include(x=>x.Identifiers).SingleOrDefaultAsync(x=>x.Id==id,cancellationToken);return row is null?null:Map(row);}
 public async Task<InsuredPersonSummary> RegisterAsync(InsuredPersonDraft draft,CancellationToken cancellationToken=default){
  var now=DateTimeOffset.UtcNow;
  if(draft.OrganizationUnitId is not Guid organizationUnitId || !await context.CanAccessUnitAsync(organizationUnitId,scopes.ScopeIds,cancellationToken))
   throw new InsuredRegistryConflictException("A valid organization unit within the caller scope is required.");
  var effectiveDate=DateOnly.FromDateTime(now.UtcDateTime);
  var unitExists=await context.OrganizationUnits.AsNoTracking().AnyAsync(x=>x.Id==organizationUnitId&&x.Status=="active"&&x.EffectiveFrom<=effectiveDate&&(x.EffectiveTo==null||x.EffectiveTo>=effectiveDate),cancellationToken);
  if(!unitExists)throw new InsuredRegistryConflictException("The organization unit is inactive or outside its effective date range.");
  var row=new InsuredPersonRecord{Id=Guid.NewGuid(),OrganizationUnitId=organizationUnitId,PersonNumber=draft.PersonNumber,GivenName=draft.GivenName,FamilyName=draft.FamilyName,OtherNames=draft.OtherNames,DateOfBirth=draft.DateOfBirth,SexCode=draft.SexCode,CountryCode=draft.CountryCode,JurisdictionCode=draft.JurisdictionCode,Status="pending_review",CreatedAt=now,UpdatedAt=now,Version=1,Identifiers=(draft.Identifiers??Array.Empty<InsuredIdentifierDraft>()).Select(x=>new InsuredIdentifierRecord{Id=Guid.NewGuid(),IssuingCountryCode=x.IssuingCountryCode,IdentifierTypeCode=x.IdentifierTypeCode,IdentifierValue=x.IdentifierValue,IsPrimary=x.IsPrimary,CreatedAt=now}).ToList()};
  context.InsuredPeople.Add(row);try{await context.SaveChangesAsync(cancellationToken);}catch(DbUpdateException ex)when(ex.InnerException is PostgresException pg&&pg.SqlState==PostgresErrorCodes.UniqueViolation){throw new InsuredRegistryConflictException("Person number or registration identifier is already assigned.");}return Map(row);
 }
 private static InsuredPersonSummary Map(InsuredPersonRecord x)=>new(x.Id,x.PersonNumber,x.GivenName,x.FamilyName,x.OtherNames,x.DateOfBirth,x.SexCode,x.CountryCode,x.JurisdictionCode,x.Status,x.CreatedAt,x.UpdatedAt,x.Version,x.Identifiers.OrderByDescending(i=>i.IsPrimary).ThenBy(i=>i.IdentifierTypeCode).Select(i=>new InsuredIdentifierSummary(i.Id,i.IssuingCountryCode,i.IdentifierTypeCode,i.IdentifierValue,i.IsPrimary)).ToArray());
}
