using Microsoft.AspNetCore.Authorization;

namespace SocialInsurance.Platform.Infrastructure.Authorization;

public sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;
