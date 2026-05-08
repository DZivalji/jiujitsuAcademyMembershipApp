using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Identity;

public sealed class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<AdminUser> _passwordHasher = new();

    public string HashPassword(AdminUser adminUser, string password)
    {
        return _passwordHasher.HashPassword(adminUser, password);
    }

    public bool VerifyPassword(AdminUser adminUser, string passwordHash, string providedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(adminUser, passwordHash, providedPassword);
        return result != PasswordVerificationResult.Failed;
    }
}
