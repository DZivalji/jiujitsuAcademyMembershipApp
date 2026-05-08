using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JiuJitsuAcademyMembershipApp.Application.Auth;
using JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;
using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Application.Common;
using JiuJitsuAcademyMembershipApp.Domain.Entities;
using JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;
using Microsoft.IdentityModel.Tokens;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Identity;

public sealed class JwtTokenService(
    JwtSettings jwtSettings,
    IAppClock appClock) : IJwtTokenService
{
    public AuthTokenDto CreateAccessToken(AdminUser adminUser)
    {
        var issuedAtUtc = appClock.UtcNow;
        var expiresAtUtc = issuedAtUtc.AddMinutes(jwtSettings.AccessTokenLifetimeMinutes);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey));
        var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, adminUser.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, adminUser.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, adminUser.Email),
            new Claim(ClaimTypes.Email, adminUser.Email),
            new Claim(ClaimTypes.Name, adminUser.FullName),
            new Claim(ClaimTypes.Role, AuthConstants.AdminRole)
        };

        var jwtToken = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            claims: claims,
            notBefore: issuedAtUtc,
            expires: expiresAtUtc,
            signingCredentials: signingCredentials);

        return new AuthTokenDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken),
            TokenType = AuthConstants.BearerTokenType,
            ExpiresIn = jwtSettings.AccessTokenLifetimeMinutes * 60,
            ExpiresAtUtc = expiresAtUtc
        };
    }
}
