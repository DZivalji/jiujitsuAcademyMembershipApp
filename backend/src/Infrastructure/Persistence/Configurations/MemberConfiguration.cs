using JiuJitsuAcademyMembershipApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Persistence.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("members");

        builder.HasKey(member => member.Id);

        builder.Property(member => member.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(member => member.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(member => member.Email)
            .HasMaxLength(256);

        builder.Property(member => member.NormalizedEmail)
            .HasMaxLength(256);

        builder.Property(member => member.Phone)
            .HasMaxLength(32);

        builder.Property(member => member.NormalizedPhone)
            .HasMaxLength(32);

        builder.Property(member => member.PinHash)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(member => member.PinLookupHash)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(member => member.Notes)
            .HasMaxLength(2000);

        builder.Property(member => member.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(member => member.CreatedAtUtc)
            .IsRequired();

        builder.Property(member => member.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(member => member.NormalizedEmail)
            .IsUnique()
            .HasFilter($"\"{nameof(Member.DeletedAtUtc)}\" IS NULL AND \"{nameof(Member.NormalizedEmail)}\" IS NOT NULL");

        builder.HasIndex(member => member.NormalizedPhone)
            .IsUnique()
            .HasFilter($"\"{nameof(Member.DeletedAtUtc)}\" IS NULL AND \"{nameof(Member.NormalizedPhone)}\" IS NOT NULL");

        builder.HasIndex(member => member.PinLookupHash)
            .IsUnique()
            .HasFilter($"\"{nameof(Member.DeletedAtUtc)}\" IS NULL");

        builder.HasIndex(member => new { member.LastName, member.FirstName, member.DateOfBirth });

        builder.HasIndex(member => member.Status);
    }
}
