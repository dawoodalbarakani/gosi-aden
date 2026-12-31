namespace SocialInsurance.Platform.Infrastructure.Persistence.Entities;

public sealed class OrganizationUnitRecord
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UnitTypeCode { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
    public string Status { get; set; } = "active";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public int Version { get; set; } = 1;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public OrganizationUnitRecord? Parent { get; set; }
}

public sealed class OrganizationUnitClosureRecord
{
    public Guid AncestorId { get; set; }
    public Guid DescendantId { get; set; }
    public int Depth { get; set; }
}
