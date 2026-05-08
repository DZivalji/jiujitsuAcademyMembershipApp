using FluentAssertions;
using JiuJitsuAcademyMembershipApp.Domain.Entities;
using JiuJitsuAcademyMembershipApp.Infrastructure.Identity;

namespace JiuJitsuAcademyMembershipApp.UnitTests.Auth;

public class PasswordHasherServiceTests
{
    [Fact]
    public void HashPassword_Should_Create_A_Verifiable_Hash()
    {
        var service = new PasswordHasherService();
        var adminUser = new AdminUser
        {
            Id = Guid.NewGuid(),
            Email = "admin@example.com",
            NormalizedEmail = "ADMIN@EXAMPLE.COM",
            FullName = "Admin User",
            IsActive = true
        };

        var passwordHash = service.HashPassword(adminUser, "Secret123!");

        passwordHash.Should().NotBeNullOrWhiteSpace();
        service.VerifyPassword(adminUser, passwordHash, "Secret123!").Should().BeTrue();
        service.VerifyPassword(adminUser, passwordHash, "WrongPassword").Should().BeFalse();
    }
}
