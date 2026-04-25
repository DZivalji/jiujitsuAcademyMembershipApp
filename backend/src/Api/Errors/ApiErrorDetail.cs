namespace JiuJitsuAcademyMembershipApp.Api.Errors;

public class ApiErrorDetail
{
    public required string Field { get; init; }

    public required string Message { get; init; }
}
