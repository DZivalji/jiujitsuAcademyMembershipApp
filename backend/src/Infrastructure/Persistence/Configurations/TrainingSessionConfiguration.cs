using JiuJitsuAcademyMembershipApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Persistence.Configurations;

public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> builder)
    {
        builder.ToTable("training_sessions", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_training_sessions_ends_after_starts",
                $"\"{nameof(TrainingSession.EndsAtUtc)}\" > \"{nameof(TrainingSession.StartsAtUtc)}\"");

            tableBuilder.HasCheckConstraint(
                "CK_training_sessions_capacity_positive",
                $"\"{nameof(TrainingSession.Capacity)}\" IS NULL OR \"{nameof(TrainingSession.Capacity)}\" > 0");
        });

        builder.HasKey(trainingSession => trainingSession.Id);

        builder.Property(trainingSession => trainingSession.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(trainingSession => trainingSession.InstructorName)
            .HasMaxLength(200);

        builder.Property(trainingSession => trainingSession.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(trainingSession => trainingSession.CreatedAtUtc)
            .IsRequired();

        builder.Property(trainingSession => trainingSession.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(trainingSession => trainingSession.StartsAtUtc);

        builder.HasIndex(trainingSession => new { trainingSession.Status, trainingSession.StartsAtUtc });

    }
}
