namespace SocialInsurance.Platform.Abstractions.Organization;

public sealed record OrganizationUnitDraft(
    string Code, string Name, string UnitTypeCode, Guid? ParentId,
    DateOnly EffectiveFrom, DateOnly? EffectiveTo);

public sealed record OrganizationUnitSummary(
    Guid Id, string Code, string Name, string UnitTypeCode, Guid? ParentId,
    string Status, DateOnly EffectiveFrom, DateOnly? EffectiveTo, int Version);

public interface IOrganizationUnitStore
{
    Task<IReadOnlyList<OrganizationUnitSummary>> ListAsync(CancellationToken cancellationToken = default);
    Task<OrganizationUnitSummary?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OrganizationUnitSummary> CreateAsync(OrganizationUnitDraft draft, CancellationToken cancellationToken = default);
}
