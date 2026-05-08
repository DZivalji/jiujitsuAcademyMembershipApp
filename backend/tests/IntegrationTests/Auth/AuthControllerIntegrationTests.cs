using System.Net;
using System.Net.Http.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentAssertions;
using JiuJitsuAcademyMembershipApp.Api.Errors;
using JiuJitsuAcademyMembershipApp.Api.Responses;
using JiuJitsuAcademyMembershipApp.Application.Auth.DTOs;
using JiuJitsuAcademyMembershipApp.Application.Auth.Services;
using JiuJitsuAcademyMembershipApp.Domain.Entities;
using JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;
using JiuJitsuAcademyMembershipApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace JiuJitsuAcademyMembershipApp.IntegrationTests.Auth;

public class AuthControllerIntegrationTests : IClassFixture<AuthControllerIntegrationTests.TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public AuthControllerIntegrationTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_Should_Return_Access_Token_User_And_Set_Refresh_Cookie()
    {
        await _factory.ResetDatabaseAsync();
        await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: true);

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@example.com",
            Password = "Secret123!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Headers.TryGetValues("Set-Cookie", out var cookies).Should().BeTrue();
        var setCookieHeader = cookies!.Single().ToLowerInvariant();
        setCookieHeader.Should().Contain("jj_refresh_token=");
        setCookieHeader.Should().Contain("httponly");
        setCookieHeader.Should().Contain("samesite=strict");
        setCookieHeader.Should().Contain("path=/api/auth");

        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();

        payload.Should().NotBeNull();
        payload!.Data.AccessToken.Should().NotBeNullOrWhiteSpace();
        payload.Data.TokenType.Should().Be("Bearer");
        payload.Data.User.Email.Should().Be("admin@example.com");
        payload.Data.User.Role.Should().Be("Admin");
    }

    [Fact]
    public async Task Login_Should_Return_InvalidCredentials_For_Wrong_Password()
    {
        await _factory.ResetDatabaseAsync();
        await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: true);

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@example.com",
            Password = "WrongPassword"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        payload.Should().NotBeNull();
        payload!.Error.Code.Should().Be(ApiErrorCodes.InvalidCredentials);
    }

    [Fact]
    public async Task Login_Should_Return_AccountDisabled_For_Inactive_Admin()
    {
        await _factory.ResetDatabaseAsync();
        await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: false);

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@example.com",
            Password = "Secret123!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        payload.Should().NotBeNull();
        payload!.Error.Code.Should().Be(ApiErrorCodes.AccountDisabled);
    }

    [Fact]
    public async Task Login_Preflight_Should_Return_Local_Cors_Headers()
    {
        await _factory.ResetDatabaseAsync();

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/auth/login");
        request.Headers.Add("Origin", "http://localhost:3000");
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        response.Headers.TryGetValues("Access-Control-Allow-Origin", out var allowedOrigins).Should().BeTrue();
        allowedOrigins!.Single().Should().Be("http://localhost:3000");
        response.Headers.TryGetValues("Access-Control-Allow-Credentials", out var credentials).Should().BeTrue();
        credentials!.Single().Should().Be("true");
    }

    [Fact]
    public async Task Refresh_Should_Rotate_Refresh_Token_And_Return_New_Access_Token()
    {
        await _factory.ResetDatabaseAsync();
        await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: true);

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@example.com",
            Password = "Secret123!"
        });

        var refreshResponse = await client.PostAsync("/api/auth/refresh", content: null);

        refreshResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        refreshResponse.Headers.TryGetValues("Set-Cookie", out var cookies).Should().BeTrue();
        cookies!.Single().Should().Contain("jj_refresh_token=");

        var payload = await refreshResponse.Content.ReadFromJsonAsync<ApiResponse<RefreshResponseDto>>();

        payload.Should().NotBeNull();
        payload!.Data.AccessToken.Should().NotBeNullOrWhiteSpace();
        payload.Data.TokenType.Should().Be("Bearer");

        var tokens = await _factory.GetRefreshTokensAsync();
        tokens.Should().HaveCount(2);
        tokens.Count(token => token.RevokedAtUtc.HasValue).Should().Be(1);
        tokens.Count(token => !token.RevokedAtUtc.HasValue).Should().Be(1);
    }

    [Fact]
    public async Task Refresh_Should_Reject_A_Previously_Rotated_Refresh_Token()
    {
        await _factory.ResetDatabaseAsync();
        await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: true);

        var rotatingClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        var loginResponse = await rotatingClient.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@example.com",
            Password = "Secret123!"
        });

        loginResponse.Headers.TryGetValues("Set-Cookie", out var loginCookies).Should().BeTrue();
        var originalRefreshCookie = loginCookies!
            .Single(cookie => cookie.StartsWith("jj_refresh_token=", StringComparison.OrdinalIgnoreCase))
            .Split(';', 2)[0];

        var rotationResponse = await rotatingClient.PostAsync("/api/auth/refresh", content: null);
        rotationResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var replayClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });

        using var replayRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh");
        replayRequest.Headers.Add("Cookie", originalRefreshCookie);

        var replayResponse = await replayClient.SendAsync(replayRequest);

        replayResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var replayPayload = await replayResponse.Content.ReadFromJsonAsync<ApiErrorResponse>();
        replayPayload.Should().NotBeNull();
        replayPayload!.Error.Code.Should().Be(ApiErrorCodes.InvalidRefreshToken);

        var tokens = await _factory.GetRefreshTokensAsync();
        tokens.Should().HaveCount(2);
        tokens.Count(token => token.RevokedAtUtc.HasValue).Should().Be(1);
        tokens.Count(token => !token.RevokedAtUtc.HasValue).Should().Be(1);
    }

    [Fact]
    public async Task Logout_Should_Revoke_Refresh_Token_And_Clear_Cookie()
    {
        await _factory.ResetDatabaseAsync();
        await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: true);

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@example.com",
            Password = "Secret123!"
        });

        var response = await client.PostAsync("/api/auth/logout", content: null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Headers.TryGetValues("Set-Cookie", out var cookies).Should().BeTrue();
        cookies!.Single().ToLowerInvariant().Should().Contain("jj_refresh_token=");

        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<LogoutResponseDto>>();
        payload.Should().NotBeNull();
        payload!.Data.LoggedOut.Should().BeTrue();

        var tokens = await _factory.GetRefreshTokensAsync();
        tokens.Should().ContainSingle(token => token.RevokedAtUtc.HasValue);
    }

    [Fact]
    public async Task Me_Should_Return_Unauthorized_When_Request_Is_Not_Authenticated()
    {
        await _factory.ResetDatabaseAsync();

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync("/api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        payload.Should().NotBeNull();
        payload!.Error.Code.Should().Be(ApiErrorCodes.Unauthorized);
    }

    [Fact]
    public async Task Me_Should_Return_Current_Admin_When_Bearer_Token_Is_Valid()
    {
        await _factory.ResetDatabaseAsync();
        var adminUserId = await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: true);

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var token = _factory.CreateAccessToken(adminUserId, "admin@example.com", "Admin User", role: "Admin");
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<AuthUserDto>>();

        payload.Should().NotBeNull();
        payload!.Data.Id.Should().Be(adminUserId);
        payload.Data.Email.Should().Be("admin@example.com");
        payload.Data.Role.Should().Be("Admin");
    }

    [Fact]
    public async Task Me_Should_Return_Forbidden_When_Token_Lacks_Admin_Role()
    {
        await _factory.ResetDatabaseAsync();
        var adminUserId = await _factory.SeedAdminAsync("admin@example.com", "Secret123!", isActive: true);

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var token = _factory.CreateAccessToken(adminUserId, "admin@example.com", "Admin User", role: null);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        payload.Should().NotBeNull();
        payload!.Error.Code.Should().Be(ApiErrorCodes.Forbidden);
    }

    public sealed class TestApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"auth-tests-{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configurationBuilder) =>
            {
                configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["DevelopmentAdmin:AutoSeed"] = "false"
                });
            });
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<AppDbContext>();
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase(_databaseName));
            });
        }

        public async Task ResetDatabaseAsync()
        {
            using var scope = Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.EnsureCreatedAsync();
        }

        public async Task<Guid> SeedAdminAsync(string email, string password, bool isActive)
        {
            using var scope = Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
            var nowUtc = new DateTime(2026, 4, 28, 12, 0, 0, DateTimeKind.Utc);
            var adminUser = new AdminUser
            {
                Id = Guid.NewGuid(),
                Email = email,
                NormalizedEmail = email.Trim().ToUpperInvariant(),
                FullName = "Admin User",
                IsActive = isActive,
                CreatedAtUtc = nowUtc,
                UpdatedAtUtc = nowUtc
            };

            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, password);

            dbContext.AdminUsers.Add(adminUser);
            await dbContext.SaveChangesAsync();
            return adminUser.Id;
        }

        public async Task<List<AdminRefreshToken>> GetRefreshTokensAsync()
        {
            using var scope = Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            return await dbContext.AdminRefreshTokens
                .AsNoTracking()
                .OrderBy(token => token.CreatedAtUtc)
                .ToListAsync();
        }

        public string CreateAccessToken(Guid adminUserId, string email, string fullName, string? role)
        {
            using var scope = Services.CreateScope();
            var jwtSettings = scope.ServiceProvider.GetRequiredService<JwtSettings>();
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey));
            var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, adminUserId.ToString()),
                new(ClaimTypes.NameIdentifier, adminUserId.ToString()),
                new(JwtRegisteredClaimNames.Email, email),
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Name, fullName)
            };

            if (!string.IsNullOrWhiteSpace(role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var jwtToken = new JwtSecurityToken(
                issuer: jwtSettings.Issuer,
                audience: jwtSettings.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow.AddMinutes(-1),
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: signingCredentials);

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }
    }
}
