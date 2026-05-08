using JiuJitsuAcademyMembershipApp.Domain.Enums;

namespace JiuJitsuAcademyMembershipApp.Domain.Entities;

public class Member
{
    public Guid Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? NormalizedEmail { get; set; }

    public string? Phone { get; set; }

    public string? NormalizedPhone { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string PinHash { get; set; } = string.Empty;

    public string PinLookupHash { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public MemberStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();

    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
