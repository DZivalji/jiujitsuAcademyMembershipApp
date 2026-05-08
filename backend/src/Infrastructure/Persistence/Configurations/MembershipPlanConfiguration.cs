using JiuJitsuAcademyMembershipApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Persistence.Configurations;

public class MembershipPlanConfiguration : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> builder)
    {
        builder.ToTable("membership_plans", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_membership_plans_price_non_negative",
                $"\"{nameof(MembershipPlan.Price)}\" >= 0");
        });

        builder.HasKey(membershipPlan => membershipPlan.Id);

        builder.Property(membershipPlan => membershipPlan.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(membershipPlan => membershipPlan.Description)
            .HasMaxLength(1000);

        builder.Property(membershipPlan => membershipPlan.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(membershipPlan => membershipPlan.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(membershipPlan => membershipPlan.CreatedAtUtc)
            .IsRequired();

        builder.Property(membershipPlan => membershipPlan.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(membershipPlan => membershipPlan.Name)
            .IsUnique();

        builder.HasIndex(membershipPlan => membershipPlan.Status);

    }
}
