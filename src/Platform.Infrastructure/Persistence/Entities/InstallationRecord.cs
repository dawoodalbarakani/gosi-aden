namespace SocialInsurance.Platform.Infrastructure.Persistence.Entities;

public sealed class InstallationRecord
{
    public Guid Id { get; set; }
    public int SingletonKey { get; set; } = 1;
    public string ProductVersion { get; set; } = "0.1.0";
    public string Environment { get; set; } = "unconfigured";
    public string LifecycleState { get; set; } = "unprovisioned";
    public DateTimeOffset CreatedAt { get; set; }
    public InstitutionProfileRecord? InstitutionProfile { get; set; }
}
