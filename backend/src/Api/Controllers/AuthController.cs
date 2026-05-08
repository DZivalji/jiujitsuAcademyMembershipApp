using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using JiuJitsuAcademyMembershipApp.Api.Errors;
using JiuJitsuAcademyMembershipApp.Api.Responses;
using JiuJitsuAcademyMembershipApp.Api.Extensions;
using JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;
using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JiuJitsuAcademyMembershipApp.Api.Controllers;

[Route("api/auth")]
public sealed class AuthController(
    IAuthService authService,
    JwtSettings jwtSettings,
    IWebHostEnvironment hostEnvironment) : ApiControllerBase
{
    private const string RefreshTokenCookieName = "jj_refresh_token";
    private const string RefreshTokenCookiePath = "/api/auth";

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request.Email, request.Password, cancellationToken);

        SetRefreshTokenCookie(result.RefreshToken);

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Data = new LoginResponseDto
            {
                AccessToken = result.Token.AccessToken,
                TokenType = result.Token.TokenType,
                ExpiresIn = result.Token.ExpiresIn,
                ExpiresAtUtc = result.Token.ExpiresAtUtc,
                User = result.User
            }
        });
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<RefreshResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<RefreshResponseDto>>> Refresh(CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshToken) ||
            string.IsNullOrWhiteSpace(refreshToken))
        {
            return Unauthorized(ApiErrorFactory.Create(
                ApiErrorCodes.InvalidRefreshToken,
                "The refresh token is invalid."));
        }

        var result = await authService.RefreshAsync(refreshToken, cancellationToken);

        SetRefreshTokenCookie(result.RefreshToken);

        return Ok(new ApiResponse<RefreshResponseDto>
        {
            Data = new RefreshResponseDto
            {
                AccessToken = result.Token.AccessToken,
                TokenType = result.Token.TokenType,
                ExpiresIn = result.Token.ExpiresIn,
                ExpiresAtUtc = result.Token.ExpiresAtUtc
            }
        });
    }

    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse<LogoutResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<LogoutResponseDto>>> Logout(CancellationToken cancellationToken)
    {
        Request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshToken);

        await authService.LogoutAsync(refreshToken, cancellationToken);
        ClearRefreshTokenCookie();

        return Ok(new ApiResponse<LogoutResponseDto>
        {
            Data = new LogoutResponseDto
            {
                LoggedOut = true
            }
        });
    }

    [HttpGet("me")]
    [Authorize(Policy = JiuJitsuAcademyMembershipApp.Api.Extensions.AuthenticationServiceCollectionExtensions.AdminOnlyPolicy)]
    [ProducesResponseType(typeof(ApiResponse<AuthUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<AuthUserDto>>> Me(CancellationToken cancellationToken)
    {
        var userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!Guid.TryParse(userIdClaim, out var adminUserId))
        {
            return Unauthorized(ApiErrorFactory.Create(
                ApiErrorCodes.Unauthorized,
                "Authentication is required."));
        }

        var currentUser = await authService.GetCurrentUserAsync(adminUserId, cancellationToken);

        if (currentUser is null)
        {
            return Unauthorized(ApiErrorFactory.Create(
                ApiErrorCodes.Unauthorized,
                "Authentication is required."));
        }

        return Ok(new ApiResponse<AuthUserDto>
        {
            Data = currentUser
        });
    }

    private void SetRefreshTokenCookie(string refreshToken)
    {
        Response.Cookies.Append(
            RefreshTokenCookieName,
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Strict,
                Path = RefreshTokenCookiePath,
                Secure = ShouldUseSecureCookie(),
                MaxAge = TimeSpan.FromDays(jwtSettings.RefreshTokenLifetimeDays)
            });
    }

    private void ClearRefreshTokenCookie()
    {
        Response.Cookies.Delete(
            RefreshTokenCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Strict,
                Path = RefreshTokenCookiePath,
                Secure = ShouldUseSecureCookie()
            });
    }

    private bool ShouldUseSecureCookie()
    {
        return !hostEnvironment.IsDevelopment() || Request.IsHttps;
    }
}
