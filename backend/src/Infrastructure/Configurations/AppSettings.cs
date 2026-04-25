namespace JiuJitsuAcademyMembershipApp.Infrastructure.Configurations;

public sealed class AppSettings
{
    public const string SectionName = "App";

    public string Name { get; init; } = string.Empty;

    public string AcademyTimeZone { get; init; } = string.Empty;
}
