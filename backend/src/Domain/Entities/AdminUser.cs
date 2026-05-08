namespace JiuJitsuAcademyMembershipApp.Domain.Entities;

public class AdminUser
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string NormalizedEmail { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public ICollection<AdminRefreshToken> RefreshTokens { get; set; } = new List<AdminRefreshToken>();

    public ICollection<Attendance> UpdatedAttendances { get; set; } = new List<Attendance>();
}
