using FluentAssertions;
using JiuJitsuAcademyMembershipApp.Application;
using JiuJitsuAcademyMembershipApp.Domain;

namespace JiuJitsuAcademyMembershipApp.UnitTests.Architecture;

public class ProjectStructureTests
{
    [Fact]
    public void LayerMarkers_Should_Be_Accessible_To_Unit_Tests()
    {
        typeof(ApplicationAssemblyMarker).Assembly.FullName.Should().NotBeNullOrWhiteSpace();
        typeof(DomainAssemblyMarker).Assembly.FullName.Should().NotBeNullOrWhiteSpace();
    }
}
