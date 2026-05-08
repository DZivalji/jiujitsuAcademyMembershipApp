namespace JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;

public sealed class RefreshResponseDto
{
    public required string AccessToken { get; init; }

    public required string TokenType { get; init; }

    public required int ExpiresIn { get; init; }

    public required DateTime ExpiresAtUtc { get; init; }
}
