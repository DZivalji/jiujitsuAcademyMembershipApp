namespace JiuJitsuAcademyMembershipApp.Api.Responses;

public class ApiResponse<T>
{
    public required T Data { get; init; }
}
