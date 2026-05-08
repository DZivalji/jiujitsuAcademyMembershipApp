using JiuJitsuAcademyMembershipApp.Application.Common;
using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Infrastructure.Identity;
using JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;
using JiuJitsuAcademyMembershipApp.Infrastructure.Persistence;
using JiuJitsuAcademyMembershipApp.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JiuJitsuAcademyMembershipApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var appSettings = BindAppSettings(configuration);
        var jwtSettings = BindJwtSettings(configuration);
        var databaseSettings = BindDatabaseSettings(configuration);

        services.AddSingleton(appSettings);
        services.AddSingleton(jwtSettings);
        services.AddSingleton(databaseSettings);
        services.AddSingleton<IAppClock>(_ =>
            new SystemAppClock(ResolveAcademyTimeZone(appSettings.AcademyTimeZone)));
        services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(databaseSettings.ConnectionString));

        return services;
    }

    private static AppSettings BindAppSettings(IConfiguration configuration)
    {
        var settings = new AppSettings
        {
            Name = configuration[$"{AppSettings.SectionName}:{nameof(AppSettings.Name)}"] ?? string.Empty,
            AcademyTimeZone = configuration[$"{AppSettings.SectionName}:{nameof(AppSettings.AcademyTimeZone)}"] ?? string.Empty
        };

        if (string.IsNullOrWhiteSpace(settings.Name))
        {
            throw new InvalidOperationException(
                $"Missing configuration value: {AppSettings.SectionName}:{nameof(AppSettings.Name)}.");
        }

        if (string.IsNullOrWhiteSpace(settings.AcademyTimeZone))
        {
            throw new InvalidOperationException(
                $"Missing configuration value: {AppSettings.SectionName}:{nameof(AppSettings.AcademyTimeZone)}.");
        }

        return settings;
    }

    private static JwtSettings BindJwtSettings(IConfiguration configuration)
    {
        var settings = new JwtSettings
        {
            Issuer = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.Issuer)}"] ?? string.Empty,
            Audience = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.Audience)}"] ?? string.Empty,
            SigningKey = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.SigningKey)}"] ?? string.Empty,
            AccessTokenLifetimeMinutes = ParseRequiredPositiveInt(
                configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.AccessTokenLifetimeMinutes)}"],
                $"{JwtSettings.SectionName}:{nameof(JwtSettings.AccessTokenLifetimeMinutes)}"),
            RefreshTokenLifetimeDays = ParseRequiredPositiveInt(
                configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.RefreshTokenLifetimeDays)}"],
                $"{JwtSettings.SectionName}:{nameof(JwtSettings.RefreshTokenLifetimeDays)}")
        };

        if (string.IsNullOrWhiteSpace(settings.Issuer) ||
            string.IsNullOrWhiteSpace(settings.Audience) ||
            string.IsNullOrWhiteSpace(settings.SigningKey))
        {
            throw new InvalidOperationException(
                $"Missing one or more required configuration values in the {JwtSettings.SectionName} section.");
        }

        if (settings.AccessTokenLifetimeMinutes <= 0)
        {
            throw new InvalidOperationException(
                $"{JwtSettings.SectionName}:{nameof(JwtSettings.AccessTokenLifetimeMinutes)} must be greater than zero.");
        }

        if (settings.RefreshTokenLifetimeDays <= 0)
        {
            throw new InvalidOperationException(
                $"{JwtSettings.SectionName}:{nameof(JwtSettings.RefreshTokenLifetimeDays)} must be greater than zero.");
        }

        return settings;
    }

    private static int ParseRequiredPositiveInt(string? value, string key)
    {
        if (!int.TryParse(value, out var parsedValue) || parsedValue <= 0)
        {
            throw new InvalidOperationException(
                $"{key} must be a valid positive integer.");
        }

        return parsedValue;
    }

    private static DatabaseSettings BindDatabaseSettings(IConfiguration configuration)
    {
        var settings = new DatabaseSettings
        {
            ConnectionString = configuration[$"{DatabaseSettings.SectionName}:{nameof(DatabaseSettings.ConnectionString)}"] ?? string.Empty
        };

        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            throw new InvalidOperationException(
                "Database connection string is not configured. Set Database:ConnectionString in configuration.");
        }

        return settings;
    }

    private static TimeZoneInfo ResolveAcademyTimeZone(string academyTimeZone)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(academyTimeZone);
        }
        catch (TimeZoneNotFoundException exception)
        {
            throw new InvalidOperationException(
                $"Configured academy timezone '{academyTimeZone}' is invalid for the current host.",
                exception);
        }
        catch (InvalidTimeZoneException exception)
        {
            throw new InvalidOperationException(
                $"Configured academy timezone '{academyTimeZone}' is invalid.",
                exception);
        }
    }
}
