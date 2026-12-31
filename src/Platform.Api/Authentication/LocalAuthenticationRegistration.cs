using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using SocialInsurance.Platform.Infrastructure.Identity;

namespace SocialInsurance.Platform.Api.Authentication;

public static class LocalAuthenticationRegistration
{
    public static IServiceCollection AddLocalGosiAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var issuer = configuration["Authentication:LocalIssuer"];
        var audience = configuration["Authentication:Audience"] ?? "gosi-api";
        var encodedKey = configuration["Authentication:SigningKey"];

        if (string.IsNullOrWhiteSpace(issuer))
        {
            if (!environment.IsDevelopment() && !environment.IsEnvironment("Testing"))
                throw new InvalidOperationException("Authentication:LocalIssuer must be configured outside Development.");
            issuer = "https://gcss.momken.com";
        }

        byte[] signingKey;
        if (string.IsNullOrWhiteSpace(encodedKey))
        {
            if (!environment.IsDevelopment() && !environment.IsEnvironment("Testing"))
                throw new InvalidOperationException("Authentication:SigningKey must be configured outside Development.");
            signingKey = RandomNumberGenerator.GetBytes(64);
        }
        else
        {
            try
            {
                signingKey = Convert.FromBase64String(encodedKey);
            }
            catch (FormatException exception)
            {
                throw new InvalidOperationException("Authentication:SigningKey must be a base64-encoded key.", exception);
            }
        }

        if (signingKey.Length < 32)
            throw new InvalidOperationException("Authentication:SigningKey must contain at least 256 bits.");

        var settings = new LocalAuthenticationSettings(issuer.TrimEnd('/'), audience, signingKey);
        services.AddSingleton(settings);
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<LocalTokenIssuer>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(settings.SigningKey),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = JwtRegisteredClaimNames.Name,
                    RoleClaimType = ClaimTypes.Role
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (string.IsNullOrEmpty(context.Token) &&
                            context.Request.Cookies.TryGetValue(LocalAuthenticationEndpoints.AccessCookieName, out var cookieToken))
                        {
                            context.Token = cookieToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddScoped<IClaimsTransformation, LocalIdentityClaimsTransformation>();
        return services;
    }
}
