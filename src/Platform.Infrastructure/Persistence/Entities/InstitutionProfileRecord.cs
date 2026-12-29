namespace SocialInsurance.Platform.Infrastructure.Persistence.Entities;

public sealed class InstitutionProfileRecord
{
    public Guid Id { get; set; }
    public Guid InstallationId { get; set; }
    public string OfficialName { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public string JurisdictionCode { get; set; } = string.Empty;
    public string DefaultLanguage { get; set; } = "ar";
    public string TimeZone { get; set; } = "UTC";
    public int ProfileVersion { get; set; } = 1;
    public string Status { get; set; } = "draft";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public InstallationRecord Installation { get; set; } = null!;
}
