using JiuJitsuAcademyMembershipApp.Application.Common;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Services;

public sealed class SystemAppClock(TimeZoneInfo academyTimeZone) : IAppClock
{
    public DateTime UtcNow => DateTime.UtcNow;

    public TimeZoneInfo AcademyTimeZone { get; } = academyTimeZone;
}
