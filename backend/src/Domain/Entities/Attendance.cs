using JiuJitsuAcademyMembershipApp.Domain.Enums;

namespace JiuJitsuAcademyMembershipApp.Domain.Entities;

public class Attendance
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public Guid TrainingSessionId { get; set; }

    public DateTime CheckedInAtUtc { get; set; }

    public AttendanceSource Source { get; set; }

    public AttendanceStatus Status { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public DateTime? VoidedAtUtc { get; set; }

    public string? VoidReason { get; set; }

    public Guid? UpdatedByAdminUserId { get; set; }

    public Member Member { get; set; } = null!;

    public TrainingSession TrainingSession { get; set; } = null!;

    public AdminUser? UpdatedByAdminUser { get; set; }
}
