namespace JiuJitsuAcademyMembershipApp.Application.Common;

public interface IAppClock
{
    DateTime UtcNow { get; }

    TimeZoneInfo AcademyTimeZone { get; }
}
