using System.Security.Claims;
using System.Text;
using JiuJitsuAcademyMembershipApp.Api.Errors;
using JiuJitsuAcademyMembershipApp.Application.Auth;
using JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace JiuJitsuAcademyMembershipApp.Api.Extensions;

public static class AuthenticationServiceCollectionExtensions
{
    public const string AdminOnlyPolicy = "AdminOnly";

    public static IServiceCollection AddApiAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = new JwtSettings
        {
            Issuer = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.Issuer)}"] ?? string.Empty,
            Audience = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.Audience)}"] ?? string.Empty,
            SigningKey = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.SigningKey)}"] ?? string.Empty
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.NameIdentifier,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsJsonAsync(ApiErrorFactory.Create(
                            ApiErrorCodes.Unauthorized,
                            "Authentication is required."));
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(ApiErrorFactory.Create(
                            ApiErrorCodes.Forbidden,
                            "You do not have permission to access this resource."));
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AdminOnlyPolicy, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireRole(AuthConstants.AdminRole);
            });
        });

        return services;
    }
}
