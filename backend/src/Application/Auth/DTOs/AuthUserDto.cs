namespace JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;

public sealed class AuthUserDto
{
    public required Guid Id { get; init; }

    public required string Email { get; init; }

    public required string FullName { get; init; }

    public required string Role { get; init; }
}
