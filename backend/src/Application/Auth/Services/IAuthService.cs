using JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;

namespace JiuJitsuAcademyMembershipApp.Application.Auth.Services;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(string email, string password, CancellationToken cancellationToken);

    Task<RefreshResultDto> RefreshAsync(string refreshToken, CancellationToken cancellationToken);

    Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken);

    Task<AuthUserDto?> GetCurrentUserAsync(Guid adminUserId, CancellationToken cancellationToken);
}
