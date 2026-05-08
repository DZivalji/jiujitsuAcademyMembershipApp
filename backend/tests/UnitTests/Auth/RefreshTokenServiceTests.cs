using FluentAssertions;
using JiuJitsuAcademyMembershipApp.Infrastructure.Identity;

namespace JiuJitsuAcademyMembershipApp.UnitTests.Auth;

public class RefreshTokenServiceTests
{
    [Fact]
    public void GenerateRefreshToken_Should_Return_Unique_Base64Url_Tokens()
    {
        var service = new RefreshTokenService();

        var firstToken = service.GenerateRefreshToken();
        var secondToken = service.GenerateRefreshToken();

        firstToken.Should().NotBeNullOrWhiteSpace();
        secondToken.Should().NotBeNullOrWhiteSpace();
        firstToken.Should().NotBe(secondToken);
        firstToken.Should().NotContain("+").And.NotContain("/").And.NotContain("=");
    }

    [Fact]
    public void HashRefreshToken_Should_Be_Deterministic()
    {
        var service = new RefreshTokenService();

        var firstHash = service.HashRefreshToken("refresh-token-value");
        var secondHash = service.HashRefreshToken("refresh-token-value");

        firstHash.Should().Be(secondHash);
        firstHash.Should().NotBe("refresh-token-value");
    }
}
