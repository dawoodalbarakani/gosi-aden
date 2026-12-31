using Microsoft.AspNetCore.Identity;

namespace SocialInsurance.Platform.Infrastructure.Identity;

public sealed class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }

    public ICollection<RolePermissionGrant> PermissionGrants { get; set; } = [];
}
