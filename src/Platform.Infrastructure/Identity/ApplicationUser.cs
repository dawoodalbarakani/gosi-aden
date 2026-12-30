using Microsoft.AspNetCore.Identity;

namespace SocialInsurance.Platform.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
    public bool IsEnabled { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<UserOrganizationScope> OrganizationScopes { get; set; } = [];
}
