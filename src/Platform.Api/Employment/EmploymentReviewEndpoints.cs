using SocialInsurance.Platform.Api.Contracts;
using SocialInsurance.Platform.Application.Employment;

namespace SocialInsurance.Platform.Api.Employment;

public static class EmploymentReviewEndpoints
{
    public static IEndpointRouteBuilder MapEmploymentReviewEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/employment-review").WithTags("Employment review");
        group.MapGet("/queue", async (int? page, int? pageSize, EmploymentReviewService service, CancellationToken ct) =>
        {
            var result = await service.ListPendingAsync(page ?? 1, pageSize ?? 25, ct);
            return TypedResults.Ok(new EmploymentReviewQueueResponse(result.Items, result.Page, result.PageSize, result.TotalCount));
        })
        .RequireAuthorization("Permission:employment.review")
        .WithName("ListEmploymentReviewQueue")
        .Produces<EmploymentReviewQueueResponse>(200).Produces(401).Produces(403);

        group.MapGet("/{employmentId:guid}/history", async (Guid employmentId, int? limit, EmploymentReviewService service, CancellationToken ct) =>
        {
            var result = await service.ListEventsAsync(employmentId, limit ?? 50, ct);
            return TypedResults.Ok(new EmploymentLifecycleHistoryResponse(result));
        })
        .RequireAuthorization("Permission:employment.audit.read")
        .WithName("GetEmploymentLifecycleHistory")
        .Produces<EmploymentLifecycleHistoryResponse>(200).Produces(401).Produces(403);

        return endpoints;
    }
}
