using SocialInsurance.Platform.Abstractions.Employment;
using SocialInsurance.Platform.Application.Employment;
using Xunit;
namespace Platform.Api.Tests;
public sealed class EmploymentLifecycleServiceTests {
 [Theory][InlineData("approve")][InlineData("reject")][InlineData("suspend")][InlineData("reactivate")] public async Task Accepts_known_actions(string action){var store=new FakeStore();var result=await new EmploymentLifecycleService(store).ExecuteAsync(new(Guid.NewGuid(),action,1,ReasonCode:action=="reject"?"INVALID_DOCUMENTS":null,ActorUserId:Guid.NewGuid()));Assert.True(result.Succeeded);Assert.Equal(action,store.Last!.Action);}
 [Fact] public async Task Requires_end_date_for_end_action(){var result=await new EmploymentLifecycleService(new FakeStore()).ExecuteAsync(new(Guid.NewGuid(),"end",1,ActorUserId:Guid.NewGuid()));Assert.Equal("EMPLOYMENT_END_DATE_REQUIRED",result.ErrorCode);}
 [Fact] public async Task Requires_reason_for_rejection(){var result=await new EmploymentLifecycleService(new FakeStore()).ExecuteAsync(new(Guid.NewGuid(),"reject",1,ActorUserId:Guid.NewGuid()));Assert.Equal("EMPLOYMENT_REJECTION_REASON_REQUIRED",result.ErrorCode);}
 [Fact] public async Task Rejects_missing_actor(){var result=await new EmploymentLifecycleService(new FakeStore()).ExecuteAsync(new(Guid.NewGuid(),"approve",1));Assert.Equal("EMPLOYMENT_ACTOR_REQUIRED",result.ErrorCode);}
 [Fact] public async Task Rejects_unknown_action(){var result=await new EmploymentLifecycleService(new FakeStore()).ExecuteAsync(new(Guid.NewGuid(),"delete",1,ActorUserId:Guid.NewGuid()));Assert.Equal("EMPLOYMENT_ACTION_INVALID",result.ErrorCode);}
 private sealed class FakeStore:IEmploymentLifecycleStore {public EmploymentLifecycleCommand? Last;public Task<EmploymentSummary?> TransitionAsync(EmploymentLifecycleCommand command,CancellationToken cancellationToken=default){Last=command;return Task.FromResult<EmploymentSummary?>(new(Guid.NewGuid(),command.EmploymentId,"P-1","Synthetic Person",Guid.NewGuid(),"E-1","Synthetic Employer",new DateOnly(2026,1,1),command.EndDate,null,null,"active",DateTimeOffset.UtcNow,2,false));}}
}
