using JiuJitsuAcademyMembershipApp.Domain.Entities;
using JiuJitsuAcademyMembershipApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Persistence.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("attendances");

        builder.HasKey(attendance => attendance.Id);

        builder.Property(attendance => attendance.CheckedInAtUtc)
            .IsRequired();

        builder.Property(attendance => attendance.Source)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(attendance => attendance.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(attendance => attendance.Note)
            .HasMaxLength(500);

        builder.Property(attendance => attendance.CreatedAtUtc)
            .IsRequired();

        builder.Property(attendance => attendance.UpdatedAtUtc)
            .IsRequired();

        builder.Property(attendance => attendance.VoidReason)
            .HasMaxLength(500);

        builder.HasIndex(attendance => new { attendance.MemberId, attendance.TrainingSessionId })
            .IsUnique()
            .HasFilter($"\"{nameof(Attendance.Status)}\" <> '{AttendanceStatus.Voided}'");

        builder.HasIndex(attendance => new { attendance.TrainingSessionId, attendance.CheckedInAtUtc });

        builder.HasIndex(attendance => new { attendance.MemberId, attendance.CheckedInAtUtc });

        builder.HasOne(attendance => attendance.Member)
            .WithMany(member => member.Attendances)
            .HasForeignKey(attendance => attendance.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(attendance => attendance.TrainingSession)
            .WithMany(trainingSession => trainingSession.Attendances)
            .HasForeignKey(attendance => attendance.TrainingSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(attendance => attendance.UpdatedByAdminUser)
            .WithMany(adminUser => adminUser.UpdatedAttendances)
            .HasForeignKey(attendance => attendance.UpdatedByAdminUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
