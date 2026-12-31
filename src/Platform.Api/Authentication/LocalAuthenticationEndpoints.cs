using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Identity;

namespace SocialInsurance.Platform.Api.Authentication;

public static class LocalAuthenticationEndpoints
{
    public const string AccessCookieName = "gosi_access";
    public const string RefreshCookieName = "gosi_refresh";
    private const string TokenProvider = "GOSI.LOCAL";
    private const string BootstrapCompletedAction = "auth.bootstrap.completed";

    private static readonly string[] AdministratorPermissions =
    [
        "employers.read", "employers.create",
        "insured.read", "insured.create",
        "employment.read", "employment.create", "employment.manage",
        "employment.review", "employment.audit.read",
        "organization.units.read", "organization.units.manage"
    ];

    public static IEndpointRouteBuilder MapLocalAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/auth").WithTags("Authentication");

        group.MapPost("/bootstrap", BootstrapAsync)
            .AllowAnonymous()
            .RequireRateLimiting("local-auth")
            .WithName("BootstrapFirstAdministrator")
            .WithSummary("Create the first local administrator using a one-time deployment secret.");

        group.MapPost("/login", LoginAsync)
            .AllowAnonymous()
            .RequireRateLimiting("local-auth")
            .WithName("LocalPasswordLogin")
            .WithSummary("Authenticate a local GOSI account.");

        group.MapPost("/refresh", RefreshAsync)
            .AllowAnonymous()
            .RequireRateLimiting("local-auth")
            .WithName("RefreshLocalSession");

        group.MapPost("/logout", LogoutAsync)
            .AllowAnonymous()
            .WithName("LogoutLocalSession");

        group.MapGet("/me", (HttpContext context) =>
        {
            var user = context.User;
            return Results.Ok(new
            {
                userId = user.FindFirst(IdentityClaimTypes.LocalUserId)?.Value,
                displayName = user.FindFirst("name")?.Value,
                email = user.FindFirst("email")?.Value,
                permissions = user.FindAll(IdentityClaimTypes.Permission).Select(claim => claim.Value).Distinct().ToArray(),
                organizationScopes = user.FindAll(IdentityClaimTypes.OrganizationScope).Select(claim => claim.Value).ToArray()
            });
        })
        .RequireAuthorization()
        .WithName("GetCurrentLocalUser");

        return endpoints;
    }

    private static async Task<IResult> BootstrapAsync(
        BootstrapAdministratorRequest request,
        HttpRequest httpRequest,
        HttpContext httpContext,
        IConfiguration configuration,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IdentityPlatformDbContext dbContext,
        LocalAuthenticationSettings settings,
        LocalTokenIssuer tokenIssuer,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        var expectedToken = configuration["Bootstrap:Token"];
        var suppliedToken = httpRequest.Headers["X-GOSI-Bootstrap-Token"].ToString();
        if (string.IsNullOrWhiteSpace(expectedToken) || !FixedTimeEquals(expectedToken, suppliedToken))
            return Results.NotFound();

        if (string.IsNullOrWhiteSpace(request.UserName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.DisplayName) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["request"] = ["Username, email, display name and password are required."]
            });
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        if (await dbContext.Users.AnyAsync(cancellationToken) ||
            await dbContext.AuditEvents.AnyAsync(item => item.Action == BootstrapCompletedAction, cancellationToken))
        {
            return Results.Conflict(new { code = "BOOTSTRAP_ALREADY_COMPLETED" });
        }

        var user = new ApplicationUser
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            DisplayName = request.DisplayName.Trim(),
            IsEnabled = true,
            EmailConfirmed = true,
            LockoutEnabled = true
        };

        var createUser = await userManager.CreateAsync(user, request.Password);
        if (!createUser.Succeeded)
            return IdentityValidation(createUser);

        var role = await roleManager.FindByNameAsync("SystemAdministrator");
        if (role is null)
        {
            role = new ApplicationRole
            {
                Name = "SystemAdministrator",
                Description = "Initial GOSI platform administrator."
            };
            var createRole = await roleManager.CreateAsync(role);
            if (!createRole.Succeeded)
                return IdentityValidation(createRole);
        }

        var assignRole = await userManager.AddToRoleAsync(user, role.Name!);
        if (!assignRole.Succeeded)
            return IdentityValidation(assignRole);

        var existingPermissions = await dbContext.RolePermissionGrants
            .Where(grant => grant.RoleId == role.Id)
            .Select(grant => grant.PermissionKey)
            .ToListAsync(cancellationToken);
        foreach (var permission in AdministratorPermissions.Except(existingPermissions, StringComparer.Ordinal))
        {
            dbContext.RolePermissionGrants.Add(new RolePermissionGrant
            {
                RoleId = role.Id,
                PermissionKey = permission,
                GrantedAt = DateTimeOffset.UtcNow
            });
        }

        var loginResult = await EnsureLocalLoginAsync(user, userManager, settings, cancellationToken);
        if (!loginResult.Succeeded)
            return IdentityValidation(loginResult);

        dbContext.AuditEvents.Add(new IdentityAuditEvent
        {
            ActorUserId = user.Id,
            Action = BootstrapCompletedAction,
            TargetType = "user",
            TargetId = user.Id.ToString("D"),
            OccurredAt = DateTimeOffset.UtcNow
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await CreateSessionResponseAsync(
            httpContext, user, userManager, dbContext, tokenIssuer, settings, environment, cancellationToken);
    }

    private static async Task<IResult> LoginAsync(
        LocalLoginRequest request,
        HttpContext httpContext,
        UserManager<ApplicationUser> userManager,
        IdentityPlatformDbContext dbContext,
        LocalAuthenticationSettings settings,
        LocalTokenIssuer tokenIssuer,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Identifier) || string.IsNullOrWhiteSpace(request.Password))
            return Results.Unauthorized();

        var identifier = request.Identifier.Trim();
        var user = await userManager.FindByNameAsync(identifier)
            ?? await userManager.FindByEmailAsync(identifier);

        if (user is null || !user.IsEnabled || await userManager.IsLockedOutAsync(user))
            return Results.Unauthorized();

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            await userManager.AccessFailedAsync(user);
            return Results.Unauthorized();
        }

        await userManager.ResetAccessFailedCountAsync(user);
        var loginResult = await EnsureLocalLoginAsync(user, userManager, settings, cancellationToken);
        if (!loginResult.Succeeded)
            return Results.Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Local identity mapping failed.");

        dbContext.AuditEvents.Add(new IdentityAuditEvent
        {
            ActorUserId = user.Id,
            Action = "auth.login",
            TargetType = "user",
            TargetId = user.Id.ToString("D"),
            OccurredAt = DateTimeOffset.UtcNow,
            CorrelationId = httpContext.TraceIdentifier
        });

        return await CreateSessionResponseAsync(
            httpContext, user, userManager, dbContext, tokenIssuer, settings, environment, cancellationToken);
    }

    private static async Task<IResult> RefreshAsync(
        HttpContext httpContext,
        UserManager<ApplicationUser> userManager,
        IdentityPlatformDbContext dbContext,
        LocalTokenIssuer tokenIssuer,
        LocalAuthenticationSettings settings,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (!TryParseRefreshCookie(httpContext.Request.Cookies[RefreshCookieName], out var userId, out var sessionId, out var secret))
            return Results.Unauthorized();

        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var user = await userManager.FindByIdAsync(userId.ToString("D"));
        if (user is null || !user.IsEnabled || await userManager.IsLockedOutAsync(user))
            return Results.Unauthorized();

        var stored = await userManager.GetAuthenticationTokenAsync(user, TokenProvider, sessionId);
        if (!TryValidateStoredRefreshToken(stored, secret))
            return Results.Unauthorized();

        var nextSecret = Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(
            RandomNumberGenerator.GetBytes(48));
        var expiresAt = DateTimeOffset.UtcNow.Add(settings.RefreshTokenLifetime);
        var storedValue = HashSecret(nextSecret) + "|" + expiresAt.ToUnixTimeSeconds();

        var update = await userManager.SetAuthenticationTokenAsync(user, TokenProvider, sessionId, storedValue);
        if (!update.Succeeded)
            return IdentityValidation(update);

        dbContext.AuditEvents.Add(new IdentityAuditEvent
        {
            ActorUserId = user.Id,
            Action = "auth.refresh",
            TargetType = "user",
            TargetId = user.Id.ToString("D"),
            OccurredAt = DateTimeOffset.UtcNow,
            CorrelationId = httpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var access = tokenIssuer.Create(user);
        WriteCookies(httpContext, access, BuildRefreshCookie(user.Id, sessionId, nextSecret), settings, environment);
        return Results.Ok(new { userId = user.Id, displayName = user.DisplayName, expiresAt = access.ExpiresAt });
    }

    private static async Task<IResult> LogoutAsync(
        HttpContext httpContext,
        UserManager<ApplicationUser> userManager,
        IdentityPlatformDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (TryParseRefreshCookie(httpContext.Request.Cookies[RefreshCookieName], out var userId, out var sessionId, out _))
        {
            var user = await userManager.FindByIdAsync(userId.ToString("D"));
            if (user is not null)
            {
                await userManager.RemoveAuthenticationTokenAsync(user, TokenProvider, sessionId);
                dbContext.AuditEvents.Add(new IdentityAuditEvent
                {
                    ActorUserId = user.Id,
                    Action = "auth.logout",
                    TargetType = "user",
                    TargetId = user.Id.ToString("D"),
                    OccurredAt = DateTimeOffset.UtcNow,
                    CorrelationId = httpContext.TraceIdentifier
                });
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        ClearCookies(httpContext);
        return Results.Ok(new { signedOut = true });
    }

    private static async Task<IResult> CreateSessionResponseAsync(
        HttpContext httpContext,
        ApplicationUser user,
        UserManager<ApplicationUser> userManager,
        IdentityPlatformDbContext dbContext,
        LocalTokenIssuer tokenIssuer,
        LocalAuthenticationSettings settings,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        var sessionId = Guid.NewGuid().ToString("N");
        var refreshSecret = Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(
            RandomNumberGenerator.GetBytes(48));
        var refreshExpiresAt = DateTimeOffset.UtcNow.Add(settings.RefreshTokenLifetime);
        var storedValue = HashSecret(refreshSecret) + "|" + refreshExpiresAt.ToUnixTimeSeconds();

        var saveToken = await userManager.SetAuthenticationTokenAsync(user, TokenProvider, sessionId, storedValue);
        if (!saveToken.Succeeded)
            return IdentityValidation(saveToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        var access = tokenIssuer.Create(user);
        WriteCookies(httpContext, access, BuildRefreshCookie(user.Id, sessionId, refreshSecret), settings, environment);

        return Results.Ok(new
        {
            userId = user.Id,
            displayName = user.DisplayName,
            email = user.Email,
            expiresAt = access.ExpiresAt
        });
    }

    private static async Task<IdentityResult> EnsureLocalLoginAsync(
        ApplicationUser user,
        UserManager<ApplicationUser> userManager,
        LocalAuthenticationSettings settings,
        CancellationToken cancellationToken)
    {
        var provider = LocalLoginProvider.FromIssuer(settings.Issuer);
        var subject = user.Id.ToString("D");
        var logins = await userManager.GetLoginsAsync(user);
        if (logins.Any(login => login.LoginProvider == provider && login.ProviderKey == subject))
            return IdentityResult.Success;

        return await userManager.AddLoginAsync(user, new UserLoginInfo(provider, subject, "GOSI Local"));
    }

    private static void WriteCookies(
        HttpContext context,
        AccessTokenResult access,
        string refreshCookie,
        LocalAuthenticationSettings settings,
        IWebHostEnvironment environment)
    {
        var secure = !environment.IsDevelopment() || context.Request.IsHttps;
        context.Response.Cookies.Append(AccessCookieName, access.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Strict,
            IsEssential = true,
            Path = "/",
            MaxAge = settings.AccessTokenLifetime
        });
        context.Response.Cookies.Append(RefreshCookieName, refreshCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Strict,
            IsEssential = true,
            Path = "/api/auth",
            MaxAge = settings.RefreshTokenLifetime
        });
    }

    private static void ClearCookies(HttpContext context)
    {
        context.Response.Cookies.Delete(AccessCookieName, new CookieOptions { Path = "/", SameSite = SameSiteMode.Strict });
        context.Response.Cookies.Delete(RefreshCookieName, new CookieOptions { Path = "/api/auth", SameSite = SameSiteMode.Strict });
    }

    private static string BuildRefreshCookie(Guid userId, string sessionId, string secret) =>
        userId.ToString("D") + "." + sessionId + "." + secret;

    private static bool TryParseRefreshCookie(
        string? value,
        out Guid userId,
        out string sessionId,
        out string secret)
    {
        userId = Guid.Empty;
        sessionId = string.Empty;
        secret = string.Empty;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var parts = value.Split('.', 3);
        if (parts.Length != 3 ||
            !Guid.TryParse(parts[0], out userId) ||
            !Guid.TryParseExact(parts[1], "N", out _))
            return false;

        sessionId = parts[1];
        secret = parts[2];
        return secret.Length >= 32;
    }

    private static bool TryValidateStoredRefreshToken(string? stored, string secret)
    {
        if (string.IsNullOrWhiteSpace(stored))
            return false;

        var parts = stored.Split('|', 2);
        if (parts.Length != 2 || !long.TryParse(parts[1], out var expiresUnix))
            return false;

        if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= expiresUnix)
            return false;

        try
        {
            var expected = Convert.FromHexString(parts[0]);
            var actual = SHA256.HashData(Encoding.UTF8.GetBytes(secret));
            return expected.Length == actual.Length && CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string HashSecret(string secret) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

    private static bool FixedTimeEquals(string expected, string supplied)
    {
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        var suppliedHash = SHA256.HashData(Encoding.UTF8.GetBytes(supplied));
        return CryptographicOperations.FixedTimeEquals(expectedHash, suppliedHash);
    }

    private static IResult IdentityValidation(IdentityResult result)
    {
        var errors = result.Errors
            .GroupBy(error => error.Code, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray());
        return Results.ValidationProblem(errors);
    }
}

public sealed record LocalLoginRequest(string Identifier, string Password);
public sealed record BootstrapAdministratorRequest(string UserName, string Email, string DisplayName, string Password);
