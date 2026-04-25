namespace JiuJitsuAcademyMembershipApp.Api.Errors;

public class ApiErrorResponse
{
    public required ApiError Error { get; init; }
}

public class ApiError
{
    public required string Code { get; init; }

    public required string Message { get; init; }

    public IReadOnlyCollection<ApiErrorDetail> Details { get; init; } = [];
}
