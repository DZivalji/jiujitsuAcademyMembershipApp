namespace JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;

public sealed class LoginResponseDto
{
    public required string AccessToken { get; init; }

    public required string TokenType { get; init; }

    public required int ExpiresIn { get; init; }

    public required DateTime ExpiresAtUtc { get; init; }

    public required AuthUserDto User { get; init; }
}
