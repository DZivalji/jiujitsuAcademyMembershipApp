namespace JiuJitsuAcademyMembershipApp.Api.Responses;

public class HealthResponse
{
    public required string Status { get; init; }

    public required string Environment { get; init; }

    public required DateTime TimestampUtc { get; init; }
}
