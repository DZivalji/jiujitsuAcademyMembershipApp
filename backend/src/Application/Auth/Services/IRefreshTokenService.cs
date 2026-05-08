namespace JiuJitsuAcademyMembershipApp.Application.Auth.Services;

public interface IRefreshTokenService
{
    string GenerateRefreshToken();

    string HashRefreshToken(string refreshToken);
}
