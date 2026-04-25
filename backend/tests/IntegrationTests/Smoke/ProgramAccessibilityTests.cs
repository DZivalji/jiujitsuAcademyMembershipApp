using FluentAssertions;

namespace JiuJitsuAcademyMembershipApp.IntegrationTests.Smoke;

public class ProgramAccessibilityTests
{
    [Fact]
    public void ApiProgram_Should_Be_Accessible_For_Future_Integration_Tests()
    {
        typeof(Program).Assembly.FullName.Should().NotBeNullOrWhiteSpace();
    }
}
