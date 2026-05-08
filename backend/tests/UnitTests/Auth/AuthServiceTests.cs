using FluentAssertions;
using JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;
using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Application.Common;
using JiuJitsuAcademyMembershipApp.Domain.Entities;
using JiuJitsuAcademyMembershipApp.Domain.Exceptions;
using JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;
using JiuJitsuAcademyMembershipApp.Infrastructure.Identity;
using JiuJitsuAcademyMembershipApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace JiuJitsuAcademyMembershipApp.UnitTests.Auth;

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_Should_Create_Refresh_Token_Row_And_Return_Admin_Session()
    {
        var dbContext = CreateDbContext();
        var appClock = Substitute.For<IAppClock>();
        appClock.UtcNow.Returns(new DateTime(2026, 4, 28, 12, 0, 0, DateTimeKind.Utc));
        var passwordHasher = Substitute.For<IPasswordHasherService>();
        var jwtTokenService = Substitute.For<IJwtTokenService>();
        var refreshTokenService = Substitute.For<IRefreshTokenService>();
        var settings = CreateJwtSettings();

        var adminUser = new AdminUser
        {
            Id = Guid.NewGuid(),
            Email = "admin@example.com",
            NormalizedEmail = "ADMIN@EXAMPLE.COM",
            PasswordHash = "stored-hash",
            FullName = "Admin User",
            IsActive = true,
            CreatedAtUtc = appClock.UtcNow,
            UpdatedAtUtc = appClock.UtcNow
        };

        await dbContext.AdminUsers.AddAsync(adminUser);
        await dbContext.SaveChangesAsync();

        passwordHasher.VerifyPassword(adminUser, adminUser.PasswordHash, "Secret123!").Returns(true);
        var loginExpiry = appClock.UtcNow.AddMinutes(15);
        jwtTokenService.CreateAccessToken(adminUser).Returns(new AuthTokenDto
        {
            AccessToken = "jwt-token",
            TokenType = "Bearer",
            ExpiresIn = 900,
            ExpiresAtUtc = loginExpiry
        });
        refreshTokenService.GenerateRefreshToken().Returns("raw-refresh-token");
        refreshTokenService.HashRefreshToken("raw-refresh-token").Returns("refresh-hash");

        var service = CreateService(
            dbContext,
            appClock,
            settings,
            passwordHasher,
            jwtTokenService,
            refreshTokenService);

        var result = await service.LoginAsync("admin@example.com", "Secret123!", CancellationToken.None);

        result.User.Email.Should().Be(adminUser.Email);
        result.Token.AccessToken.Should().Be("jwt-token");
        result.RefreshToken.Should().Be("raw-refresh-token");

        var storedToken = await dbContext.AdminRefreshTokens.SingleAsync();
        storedToken.AdminUserId.Should().Be(adminUser.Id);
        storedToken.TokenHash.Should().Be("refresh-hash");
        storedToken.RevokedAtUtc.Should().BeNull();
        storedToken.ExpiresAtUtc.Should().Be(appClock.UtcNow.AddDays(settings.RefreshTokenLifetimeDays));
    }

    [Fact]
    public async Task RefreshAsync_Should_Rotate_Refresh_Token_And_Revoke_Previous_Token()
    {
        var dbContext = CreateDbContext();
        var appClock = Substitute.For<IAppClock>();
        var nowUtc = new DateTime(2026, 4, 28, 12, 0, 0, DateTimeKind.Utc);
        appClock.UtcNow.Returns(nowUtc);
        var passwordHasher = Substitute.For<IPasswordHasherService>();
        var jwtTokenService = Substitute.For<IJwtTokenService>();
        var refreshTokenService = Substitute.For<IRefreshTokenService>();
        var settings = CreateJwtSettings();

        var adminUser = new AdminUser
        {
            Id = Guid.NewGuid(),
            Email = "admin@example.com",
            NormalizedEmail = "ADMIN@EXAMPLE.COM",
            PasswordHash = "stored-hash",
            FullName = "Admin User",
            IsActive = true,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc
        };

        var existingToken = new AdminRefreshToken
        {
            Id = Guid.NewGuid(),
            AdminUserId = adminUser.Id,
            AdminUser = adminUser,
            TokenHash = "existing-token-hash",
            CreatedAtUtc = nowUtc.AddDays(-1),
            ExpiresAtUtc = nowUtc.AddDays(6)
        };

        await dbContext.AdminUsers.AddAsync(adminUser);
        await dbContext.AdminRefreshTokens.AddAsync(existingToken);
        await dbContext.SaveChangesAsync();

        refreshTokenService.HashRefreshToken("existing-raw-token").Returns("existing-token-hash");
        refreshTokenService.GenerateRefreshToken().Returns("replacement-raw-token");
        refreshTokenService.HashRefreshToken("replacement-raw-token").Returns("replacement-token-hash");
        jwtTokenService.CreateAccessToken(adminUser).Returns(new AuthTokenDto
        {
            AccessToken = "new-jwt-token",
            TokenType = "Bearer",
            ExpiresIn = 900,
            ExpiresAtUtc = nowUtc.AddMinutes(15)
        });

        var service = CreateService(
            dbContext,
            appClock,
            settings,
            passwordHasher,
            jwtTokenService,
            refreshTokenService);

        var result = await service.RefreshAsync("existing-raw-token", CancellationToken.None);

        result.Token.AccessToken.Should().Be("new-jwt-token");
        result.RefreshToken.Should().Be("replacement-raw-token");

        var tokens = await dbContext.AdminRefreshTokens
            .OrderBy(token => token.CreatedAtUtc)
            .ToListAsync();

        tokens.Should().HaveCount(2);
        tokens[0].RevokedAtUtc.Should().Be(nowUtc);
        tokens[0].ReplacedByTokenId.Should().Be(tokens[1].Id);
        tokens[1].TokenHash.Should().Be("replacement-token-hash");
    }

    [Fact]
    public async Task LogoutAsync_Should_Revoke_Matching_Refresh_Token()
    {
        var dbContext = CreateDbContext();
        var appClock = Substitute.For<IAppClock>();
        var nowUtc = new DateTime(2026, 4, 28, 12, 0, 0, DateTimeKind.Utc);
        appClock.UtcNow.Returns(nowUtc);
        var passwordHasher = Substitute.For<IPasswordHasherService>();
        var jwtTokenService = Substitute.For<IJwtTokenService>();
        var refreshTokenService = Substitute.For<IRefreshTokenService>();

        var token = new AdminRefreshToken
        {
            Id = Guid.NewGuid(),
            AdminUserId = Guid.NewGuid(),
            TokenHash = "logout-token-hash",
            CreatedAtUtc = nowUtc.AddDays(-1),
            ExpiresAtUtc = nowUtc.AddDays(6)
        };

        await dbContext.AdminRefreshTokens.AddAsync(token);
        await dbContext.SaveChangesAsync();

        refreshTokenService.HashRefreshToken("raw-logout-token").Returns("logout-token-hash");

        var service = CreateService(
            dbContext,
            appClock,
            CreateJwtSettings(),
            passwordHasher,
            jwtTokenService,
            refreshTokenService);

        await service.LogoutAsync("raw-logout-token", CancellationToken.None);

        (await dbContext.AdminRefreshTokens.SingleAsync()).RevokedAtUtc.Should().Be(nowUtc);
    }

    [Fact]
    public async Task LoginAsync_Should_Throw_InvalidCredentials_When_Password_Does_Not_Match()
    {
        var dbContext = CreateDbContext();
        var appClock = Substitute.For<IAppClock>();
        appClock.UtcNow.Returns(new DateTime(2026, 4, 28, 12, 0, 0, DateTimeKind.Utc));
        var passwordHasher = Substitute.For<IPasswordHasherService>();

        var adminUser = new AdminUser
        {
            Id = Guid.NewGuid(),
            Email = "admin@example.com",
            NormalizedEmail = "ADMIN@EXAMPLE.COM",
            PasswordHash = "stored-hash",
            FullName = "Admin User",
            IsActive = true
        };

        await dbContext.AdminUsers.AddAsync(adminUser);
        await dbContext.SaveChangesAsync();

        passwordHasher.VerifyPassword(adminUser, adminUser.PasswordHash, "WrongPassword").Returns(false);

        var service = CreateService(
            dbContext,
            appClock,
            CreateJwtSettings(),
            passwordHasher,
            Substitute.For<IJwtTokenService>(),
            Substitute.For<IRefreshTokenService>());

        var act = () => service.LoginAsync("admin@example.com", "WrongPassword", CancellationToken.None);

        await act.Should().ThrowAsync<InvalidCredentialsException>();
    }

    private static AuthService CreateService(
        AppDbContext dbContext,
        IAppClock appClock,
        JwtSettings settings,
        IPasswordHasherService passwordHasherService,
        IJwtTokenService jwtTokenService,
        IRefreshTokenService refreshTokenService)
    {
        return new AuthService(
            dbContext,
            appClock,
            settings,
            passwordHasherService,
            jwtTokenService,
            refreshTokenService,
            NullLogger<AuthService>.Instance);
    }

    private static JwtSettings CreateJwtSettings()
    {
        return new JwtSettings
        {
            Issuer = "issuer",
            Audience = "audience",
            SigningKey = "development-only-signing-key-at-least-32-bytes",
            AccessTokenLifetimeMinutes = 15,
            RefreshTokenLifetimeDays = 7
        };
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
