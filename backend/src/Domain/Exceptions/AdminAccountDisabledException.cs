namespace JiuJitsuAcademyMembershipApp.Domain.Exceptions;

public sealed class AdminAccountDisabledException : Exception
{
    public AdminAccountDisabledException()
        : base("The admin account is disabled.")
    {
    }
}
