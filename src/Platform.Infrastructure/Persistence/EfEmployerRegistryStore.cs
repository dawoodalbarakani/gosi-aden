using Microsoft.EntityFrameworkCore;
using Npgsql;
using SocialInsurance.Platform.Abstractions.Employers;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using SocialInsurance.Platform.Infrastructure.Authorization;
namespace SocialInsurance.Platform.Infrastructure.Persistence;
public sealed class EfEmployerRegistryStore(PlatformDbContext context,IOrganizationScopeAccessor scopes):IEmployerRegistryStore {
 public async Task<EmployerPage> ListAsync(string? search,int page,int pageSize,CancellationToken cancellationToken=default) {
  var query=context.Employers.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).AsQueryable();
  if(!string.IsNullOrWhiteSpace(search)){var escaped=search.Trim().Replace("\\","\\\\",StringComparison.Ordinal).Replace("%","\\%",StringComparison.Ordinal).Replace("_","\\_",StringComparison.Ordinal);var pattern=$"%{escaped}%";query=query.Where(x=>EF.Functions.ILike(x.EmployerNumber,pattern)||EF.Functions.ILike(x.LegalName,pattern)||(x.TradingName!=null&&EF.Functions.ILike(x.TradingName,pattern)));}
  var total=await query.CountAsync(cancellationToken);
  var rows=await query.Include(x=>x.Identifiers).OrderBy(x=>x.EmployerNumber).ThenBy(x=>x.Id).Skip((page-1)*pageSize).Take(pageSize).ToListAsync(cancellationToken);
  return new(rows.Select(Map).ToArray(),page,pageSize,total);
 }
 public async Task<EmployerSummary?> GetAsync(Guid id,CancellationToken cancellationToken=default){var row=await context.Employers.AsNoTracking().WithinOrganizationScope(context,scopes.ScopeIds).Include(x=>x.Identifiers).SingleOrDefaultAsync(x=>x.Id==id,cancellationToken);return row is null?null:Map(row);}
 public async Task<EmployerSummary> RegisterAsync(EmployerDraft draft,CancellationToken cancellationToken=default) {
  var now=DateTimeOffset.UtcNow;
  if(draft.OrganizationUnitId is not Guid organizationUnitId || !await context.CanAccessUnitAsync(organizationUnitId,scopes.ScopeIds,cancellationToken))
   throw new EmployerRegistryConflictException("A valid organization unit within the caller scope is required.");
  var effectiveDate=draft.RegisteredOn??DateOnly.FromDateTime(now.UtcDateTime);
  var unitExists=await context.OrganizationUnits.AsNoTracking().AnyAsync(x=>x.Id==organizationUnitId&&x.Status=="active"&&x.EffectiveFrom<=effectiveDate&&(x.EffectiveTo==null||x.EffectiveTo>=effectiveDate),cancellationToken);
  if(!unitExists)throw new EmployerRegistryConflictException("The organization unit is inactive or outside its effective date range.");
  var row=new EmployerRecord { Id=Guid.NewGuid(),OrganizationUnitId=organizationUnitId,EmployerNumber=draft.EmployerNumber,LegalName=draft.LegalName,TradingName=draft.TradingName,EntityTypeCode=draft.EntityTypeCode,CountryCode=draft.CountryCode,JurisdictionCode=draft.JurisdictionCode,Status="pending_review",RegisteredOn=draft.RegisteredOn,CreatedAt=now,UpdatedAt=now,Version=1,
   Identifiers=(draft.Identifiers??Array.Empty<EmployerIdentifierDraft>()).Select(x=>new EmployerIdentifierRecord {Id=Guid.NewGuid(),IssuingCountryCode=x.IssuingCountryCode,IdentifierTypeCode=x.IdentifierTypeCode,IdentifierValue=x.IdentifierValue,IsPrimary=x.IsPrimary,CreatedAt=now}).ToList() };
  context.Employers.Add(row);
  try{await context.SaveChangesAsync(cancellationToken);}
  catch(DbUpdateException ex) when(ex.InnerException is PostgresException pg&&pg.SqlState==PostgresErrorCodes.UniqueViolation){throw new EmployerRegistryConflictException("Employer number or registration identifier is already assigned.");}
  return Map(row);
 }
 private static EmployerSummary Map(EmployerRecord x)=>new(x.Id,x.EmployerNumber,x.LegalName,x.TradingName,x.EntityTypeCode,x.CountryCode,x.JurisdictionCode,x.Status,x.RegisteredOn,x.CreatedAt,x.UpdatedAt,x.Version,x.Identifiers.OrderByDescending(i=>i.IsPrimary).ThenBy(i=>i.IdentifierTypeCode).Select(i=>new EmployerIdentifierSummary(i.Id,i.IssuingCountryCode,i.IdentifierTypeCode,i.IdentifierValue,i.IsPrimary)).ToArray());
}
