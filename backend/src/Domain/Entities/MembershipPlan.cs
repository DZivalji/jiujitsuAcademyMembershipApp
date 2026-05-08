using JiuJitsuAcademyMembershipApp.Domain.Enums;

namespace JiuJitsuAcademyMembershipApp.Domain.Entities;

public class MembershipPlan
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public MembershipPlanStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
