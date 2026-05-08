using JiuJitsuAcademyMembershipApp.Domain.Enums;

namespace JiuJitsuAcademyMembershipApp.Domain.Entities;

public class Membership
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public Guid MembershipPlanId { get; set; }

    public string PlanNameSnapshot { get; set; } = string.Empty;

    public decimal PriceSnapshot { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public MembershipStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public DateTime? CancelledAtUtc { get; set; }

    public Member Member { get; set; } = null!;

    public MembershipPlan MembershipPlan { get; set; } = null!;
}
