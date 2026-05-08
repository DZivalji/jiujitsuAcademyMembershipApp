using JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;
using JiuJitsuAcademyMembershipApp.Domain.Entities;

namespace JiuJitsuAcademyMembershipApp.Application.Auth.Services;

public interface IJwtTokenService
{
    AuthTokenDto CreateAccessToken(AdminUser adminUser);
}
