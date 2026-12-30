using SocialInsurance.Platform.Abstractions.Employment;
namespace SocialInsurance.Platform.Api.Contracts;
public sealed record EmploymentLifecycleRequest(string Action,int ExpectedVersion,DateOnly? EndDate,string? ReasonCode,string? Notes);
public sealed record EmploymentLifecycleResponse(EmploymentResponse Employment) { public static EmploymentLifecycleResponse From(EmploymentSummary value)=>new(EmploymentResponse.From(value)); }
