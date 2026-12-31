namespace SocialInsurance.Platform.Infrastructure.Identity;

public sealed class RolePermissionGrant
{
    public Guid RoleId { get; set; }
    public string PermissionKey { get; set; } = string.Empty;
    public DateTimeOffset GrantedAt { get; set; } = DateTimeOffset.UtcNow;

    public ApplicationRole Role { get; set; } = null!;
}
