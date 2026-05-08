namespace JiuJitsuAcademyMembershipApp.Api.Errors;

public static class ApiErrorFactory
{
    public static ApiErrorResponse Create(
        string code,
        string message,
        IReadOnlyCollection<ApiErrorDetail>? details = null)
    {
        return new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = code,
                Message = message,
                Details = details ?? []
            }
        };
    }
}
