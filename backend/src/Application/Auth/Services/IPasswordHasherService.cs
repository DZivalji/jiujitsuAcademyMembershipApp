using JiuJitsuAcademyMembershipApp.Domain.Entities;

namespace JiuJitsuAcademyMembershipApp.Application.Auth.Services;

public interface IPasswordHasherService
{
    string HashPassword(AdminUser adminUser, string password);

    bool VerifyPassword(AdminUser adminUser, string passwordHash, string providedPassword);
}
