using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Domain.Entities;
using JiuJitsuAcademyMembershipApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JiuJitsuAcademyMembershipApp.Api.Extensions;

public static class DevelopmentBootstrapExtensions
{
    public static async Task SeedDevelopmentAdminAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        var autoSeedEnabled =
            bool.TryParse(app.Configuration["DevelopmentAdmin:AutoSeed"], out var parsedValue) &&
            parsedValue;

        if (!autoSeedEnabled)
        {
            return;
        }

        var email = app.Configuration["DevelopmentAdmin:Email"]?.Trim();
        var password = app.Configuration["DevelopmentAdmin:Password"];
        var fullName = app.Configuration["DevelopmentAdmin:FullName"]?.Trim();
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DevelopmentAdminSeeder");

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fullName))
        {
            logger.LogWarning(
                "Skipped development admin bootstrap because the DevelopmentAdmin configuration is incomplete.");
            return;
        }

        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
        var normalizedEmail = email.ToUpperInvariant();
        var existingAdmin = await dbContext.AdminUsers
            .SingleOrDefaultAsync(adminUser => adminUser.NormalizedEmail == normalizedEmail);

        if (existingAdmin is not null)
        {
            logger.LogInformation(
                "Development admin bootstrap skipped because admin user {Email} already exists.",
                email);
            return;
        }

        var nowUtc = DateTime.UtcNow;
        var adminUser = new AdminUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            NormalizedEmail = normalizedEmail,
            FullName = fullName,
            IsActive = true,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc
        };

        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, password);

        dbContext.AdminUsers.Add(adminUser);
        await dbContext.SaveChangesAsync();

        logger.LogInformation(
            "Seeded development admin user {Email} for local auth testing.",
            email);
    }
}
