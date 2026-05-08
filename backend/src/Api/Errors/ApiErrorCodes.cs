namespace JiuJitsuAcademyMembershipApp.Api.Errors;

public static class ApiErrorCodes
{
    public const string InternalServerError = "INTERNAL_SERVER_ERROR";
    public const string ValidationError = "VALIDATION_ERROR";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string Forbidden = "FORBIDDEN";
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string AccountDisabled = "ACCOUNT_DISABLED";
    public const string InvalidRefreshToken = "INVALID_REFRESH_TOKEN";
}
