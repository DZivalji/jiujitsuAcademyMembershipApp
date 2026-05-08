using JiuJitsuAcademyMembershipApp.Application.Auth;
using JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;
using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Application.Common;
using JiuJitsuAcademyMembershipApp.Domain.Entities;
using JiuJitsuAcademyMembershipApp.Domain.Exceptions;
using JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;
using JiuJitsuAcademyMembershipApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Identity;

public sealed class AuthService(
    AppDbContext dbContext,
    IAppClock appClock,
    JwtSettings jwtSettings,
    IPasswordHasherService passwordHasherService,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<LoginResultDto> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = NormalizeEmail(email);

        var adminUser = await dbContext.AdminUsers
            .SingleOrDefaultAsync(
                user => user.NormalizedEmail == normalizedEmail,
                cancellationToken);

        if (adminUser is null || !passwordHasherService.VerifyPassword(adminUser, adminUser.PasswordHash, password))
        {
            logger.LogWarning("Admin login failed for normalized email {NormalizedEmail}.", normalizedEmail);
            throw new InvalidCredentialsException();
        }

        if (!adminUser.IsActive)
        {
            logger.LogWarning("Disabled admin login attempt for admin user {AdminUserId}.", adminUser.Id);
            throw new AdminAccountDisabledException();
        }

        var token = jwtTokenService.CreateAccessToken(adminUser);
        var refreshToken = CreateRefreshTokenEntity(adminUser.Id);

        dbContext.AdminRefreshTokens.Add(refreshToken.Entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Issued admin auth session for admin user {AdminUserId}.", adminUser.Id);

        return new LoginResultDto
        {
            Token = token,
            User = MapUser(adminUser),
            RefreshToken = refreshToken.RawToken
        };
    }

    public async Task<RefreshResultDto> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new InvalidRefreshTokenException();
        }

        var refreshTokenHash = refreshTokenService.HashRefreshToken(refreshToken);
        var storedToken = await dbContext.AdminRefreshTokens
            .Include(token => token.AdminUser)
            .SingleOrDefaultAsync(token => token.TokenHash == refreshTokenHash, cancellationToken);

        if (storedToken is null || !IsRefreshTokenValid(storedToken))
        {
            logger.LogWarning("Refresh token validation failed.");
            throw new InvalidRefreshTokenException();
        }

        if (!storedToken.AdminUser.IsActive)
        {
            logger.LogWarning("Refresh denied for disabled admin user {AdminUserId}.", storedToken.AdminUserId);
            throw new AdminAccountDisabledException();
        }

        if (dbContext.Database.IsRelational())
        {
            return await RefreshRelationalAsync(storedToken, cancellationToken);
        }

        var replacementToken = CreateRefreshTokenEntity(storedToken.AdminUserId);
        var nowUtc = appClock.UtcNow;

        storedToken.RevokedAtUtc = nowUtc;
        storedToken.ReplacedByTokenId = replacementToken.Entity.Id;
        dbContext.AdminRefreshTokens.Add(replacementToken.Entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Rotated refresh token for admin user {AdminUserId}.", storedToken.AdminUserId);

        return new RefreshResultDto
        {
            Token = jwtTokenService.CreateAccessToken(storedToken.AdminUser),
            RefreshToken = replacementToken.RawToken
        };
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        var refreshTokenHash = refreshTokenService.HashRefreshToken(refreshToken);
        var storedToken = await dbContext.AdminRefreshTokens
            .SingleOrDefaultAsync(token => token.TokenHash == refreshTokenHash, cancellationToken);

        if (storedToken is null || storedToken.RevokedAtUtc.HasValue)
        {
            return;
        }

        storedToken.RevokedAtUtc = appClock.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Revoked refresh token for admin user {AdminUserId}.", storedToken.AdminUserId);
    }

    public async Task<AuthUserDto?> GetCurrentUserAsync(Guid adminUserId, CancellationToken cancellationToken)
    {
        var adminUser = await dbContext.AdminUsers
            .AsNoTracking()
            .SingleOrDefaultAsync(
                user => user.Id == adminUserId && user.IsActive,
                cancellationToken);

        return adminUser is null ? null : MapUser(adminUser);
    }

    private bool IsRefreshTokenValid(AdminRefreshToken refreshToken)
    {
        return !refreshToken.RevokedAtUtc.HasValue &&
               refreshToken.ExpiresAtUtc > appClock.UtcNow;
    }

    private async Task<RefreshResultDto> RefreshRelationalAsync(
        AdminRefreshToken storedToken,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var replacementToken = CreateRefreshTokenEntity(storedToken.AdminUserId);
        var nowUtc = appClock.UtcNow;

        dbContext.AdminRefreshTokens.Add(replacementToken.Entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        var updatedRows = await dbContext.AdminRefreshTokens
            .Where(token => token.Id == storedToken.Id &&
                            token.RevokedAtUtc == null &&
                            token.ExpiresAtUtc > nowUtc)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(token => token.RevokedAtUtc, nowUtc)
                    .SetProperty(token => token.ReplacedByTokenId, replacementToken.Entity.Id),
                cancellationToken);

        if (updatedRows != 1)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogWarning("Refresh token rotation conflicted for admin user {AdminUserId}.", storedToken.AdminUserId);
            throw new InvalidRefreshTokenException();
        }

        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation("Rotated refresh token for admin user {AdminUserId}.", storedToken.AdminUserId);

        return new RefreshResultDto
        {
            Token = jwtTokenService.CreateAccessToken(storedToken.AdminUser),
            RefreshToken = replacementToken.RawToken
        };
    }

    private (AdminRefreshToken Entity, string RawToken) CreateRefreshTokenEntity(Guid adminUserId)
    {
        var nowUtc = appClock.UtcNow;
        var rawToken = refreshTokenService.GenerateRefreshToken();

        return (new AdminRefreshToken
        {
            Id = Guid.NewGuid(),
            AdminUserId = adminUserId,
            TokenHash = refreshTokenService.HashRefreshToken(rawToken),
            CreatedAtUtc = nowUtc,
            ExpiresAtUtc = nowUtc.AddDays(jwtSettings.RefreshTokenLifetimeDays)
        }, rawToken);
    }

    private static AuthUserDto MapUser(AdminUser adminUser)
    {
        return new AuthUserDto
        {
            Id = adminUser.Id,
            Email = adminUser.Email,
            FullName = adminUser.FullName,
            Role = AuthConstants.AdminRole
        };
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToUpperInvariant();
    }
}
