using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Application.Employment;
using Xunit;
namespace Platform.Api.Tests;
public sealed class EmploymentRegistrationServiceTests {
 [Fact] public async Task Rejects_missing_person_and_employer(){var store=new FakeStore();var result=await new EmploymentRegistrationService(store).RegisterAsync(new(Guid.Empty,Guid.Empty,new DateOnly(2026,1,1),null,null,null,Guid.NewGuid()));Assert.False(result.Succeeded);Assert.Equal(0,store.Calls);}
 [Fact] public async Task Rejects_missing_creator(){var result=await new EmploymentRegistrationService(new FakeStore()).RegisterAsync(new(Guid.NewGuid(),Guid.NewGuid(),new DateOnly(2026,1,1),null,null,null,Guid.Empty));Assert.Contains(result.Diagnostics,x=>x.Code=="EMPLOYMENT_CREATOR_REQUIRED");}
 [Fact] public async Task Rejects_end_date_before_start_date(){var store=new FakeStore();var result=await new EmploymentRegistrationService(store).RegisterAsync(new(Guid.NewGuid(),Guid.NewGuid(),new DateOnly(2026,2,1),new DateOnly(2026,1,31),null,null,Guid.NewGuid()));Assert.Contains(result.Diagnostics,x=>x.Code=="EMPLOYMENT_DATE_RANGE_INVALID");}
 [Fact] public async Task Normalizes_configured_codes_and_registers(){var store=new FakeStore();var result=await new EmploymentRegistrationService(store).RegisterAsync(new(Guid.NewGuid(),Guid.NewGuid(),new DateOnly(2026,1,1),null," job-a "," branch-1 ",Guid.NewGuid()));Assert.True(result.Succeeded);Assert.Equal("JOB-A",store.Last!.JobClassificationCode);Assert.Equal("BRANCH-1",store.Last.WorkLocationCode);}
 private sealed class FakeStore:IEmploymentRegistryStore {
  public int Calls;public EmploymentDraft? Last;
  public Task<EmploymentPage> ListAsync(Guid? insuredPersonId,int page,int pageSize,CancellationToken cancellationToken=default)=>Task.FromResult(new EmploymentPage([],page,pageSize,0));
  public Task<EmploymentSummary> RegisterAsync(EmploymentDraft draft,CancellationToken cancellationToken=default){Calls++;Last=draft;return Task.FromResult(new EmploymentSummary(Guid.NewGuid(),draft.InsuredPersonId,"P-1","Test Person",draft.EmployerId,"E-1","Test Employer",draft.StartDate,draft.EndDate,draft.JobClassificationCode,draft.WorkLocationCode,"pending_review",DateTimeOffset.UtcNow,1,false));}
 }
}