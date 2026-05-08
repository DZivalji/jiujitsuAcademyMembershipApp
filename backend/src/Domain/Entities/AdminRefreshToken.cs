namespace JiuJitsuAcademyMembershipApp.Domain.Entities;

public class AdminRefreshToken
{
    public Guid Id { get; set; }

    public Guid AdminUserId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    public Guid? ReplacedByTokenId { get; set; }

    public AdminUser AdminUser { get; set; } = null!;

    public AdminRefreshToken? ReplacedByToken { get; set; }
}
