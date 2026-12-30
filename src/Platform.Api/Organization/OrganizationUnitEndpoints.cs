using SocialInsurance.Platform.Abstractions.Organization;
using SocialInsurance.Platform.Application.Organization;

namespace SocialInsurance.Platform.Api.Organization;

public sealed record CreateOrganizationUnitRequest(
    string Code, string Name, string UnitTypeCode, Guid? ParentId,
    DateOnly EffectiveFrom, DateOnly? EffectiveTo);

public static class OrganizationUnitEndpoints
{
    public static IEndpointRouteBuilder MapOrganizationUnitEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/organization-units").WithTags("Organization structure");
        group.MapGet("", async (OrganizationUnitService service, CancellationToken ct) =>
                TypedResults.Ok(await service.ListAsync(ct)))
            .RequireAuthorization("Permission:organization.units.read")
            .WithName("ListOrganizationUnits").Produces<IReadOnlyList<OrganizationUnitSummary>>(200)
            .Produces(401).Produces(403);

        group.MapGet("/{id:guid}", async (Guid id, OrganizationUnitService service, CancellationToken ct) =>
        {
            var unit = await service.GetAsync(id, ct);
            return unit is null ? Results.NotFound() : Results.Ok(unit);
        })
            .RequireAuthorization("Permission:organization.units.read")
            .WithName("GetOrganizationUnit").Produces<OrganizationUnitSummary>(200)
            .Produces(401).Produces(403).Produces(404);

        group.MapPost("", async (CreateOrganizationUnitRequest request, OrganizationUnitService service, CancellationToken ct) =>
        {
            var result = await service.CreateAsync(new OrganizationUnitDraft(
                request.Code, request.Name, request.UnitTypeCode, request.ParentId,
                request.EffectiveFrom, request.EffectiveTo), ct);
            if (!result.Succeeded) return Results.ValidationProblem(result.Errors);
            return Results.Created($"/api/v1/organization-units/{result.Unit!.Id}", result.Unit);
        })
            .RequireAuthorization("Permission:organization.units.manage")
            .WithName("CreateOrganizationUnit").Produces<OrganizationUnitSummary>(201)
            .ProducesValidationProblem().Produces(401).Produces(403).Produces(409);
        return endpoints;
    }
}
