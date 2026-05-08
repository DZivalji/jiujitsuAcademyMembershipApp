namespace JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;

public sealed class LoginRequestDto
{
    public string Email { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}
