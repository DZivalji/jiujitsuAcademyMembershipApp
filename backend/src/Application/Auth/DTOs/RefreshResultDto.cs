namespace JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;

public sealed class RefreshResultDto
{
    public required AuthTokenDto Token { get; init; }

    public required string RefreshToken { get; init; }
}
