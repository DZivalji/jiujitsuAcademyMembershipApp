using JiuJitsuAcademyMembershipApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Persistence.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("memberships", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_memberships_end_date_after_start_date",
                $"\"{nameof(Membership.EndDate)}\" IS NULL OR \"{nameof(Membership.EndDate)}\" >= \"{nameof(Membership.StartDate)}\"");

            tableBuilder.HasCheckConstraint(
                "CK_memberships_price_snapshot_non_negative",
                $"\"{nameof(Membership.PriceSnapshot)}\" >= 0");
        });

        builder.HasKey(membership => membership.Id);

        builder.Property(membership => membership.PlanNameSnapshot)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(membership => membership.PriceSnapshot)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(membership => membership.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(membership => membership.CreatedAtUtc)
            .IsRequired();

        builder.Property(membership => membership.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(membership => new { membership.MemberId, membership.StartDate });

        builder.HasIndex(membership => new { membership.MemberId, membership.Status, membership.EndDate });

        builder.HasOne(membership => membership.Member)
            .WithMany(member => member.Memberships)
            .HasForeignKey(membership => membership.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(membership => membership.MembershipPlan)
            .WithMany(membershipPlan => membershipPlan.Memberships)
            .HasForeignKey(membership => membership.MembershipPlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
