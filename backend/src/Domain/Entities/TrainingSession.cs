using JiuJitsuAcademyMembershipApp.Domain.Enums;

namespace JiuJitsuAcademyMembershipApp.Domain.Entities;

public class TrainingSession
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime StartsAtUtc { get; set; }

    public DateTime EndsAtUtc { get; set; }

    public int? Capacity { get; set; }

    public string? InstructorName { get; set; }

    public TrainingSessionStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
