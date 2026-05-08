namespace JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;

public sealed class LoginResultDto
{
    public required AuthTokenDto Token { get; init; }

    public required AuthUserDto User { get; init; }

    public required string RefreshToken { get; init; }
}
