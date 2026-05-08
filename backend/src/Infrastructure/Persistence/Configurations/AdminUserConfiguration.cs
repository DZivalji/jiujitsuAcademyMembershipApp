using JiuJitsuAcademyMembershipApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Persistence.Configurations;

public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<AdminUser> builder)
    {
        builder.ToTable("admin_users");

        builder.HasKey(adminUser => adminUser.Id);

        builder.Property(adminUser => adminUser.Email)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(adminUser => adminUser.NormalizedEmail)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(adminUser => adminUser.PasswordHash)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(adminUser => adminUser.FullName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(adminUser => adminUser.IsActive)
            .IsRequired();

        builder.Property(adminUser => adminUser.CreatedAtUtc)
            .IsRequired();

        builder.Property(adminUser => adminUser.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(adminUser => adminUser.Email)
            .IsUnique();

        builder.HasIndex(adminUser => adminUser.NormalizedEmail)
            .IsUnique();

        builder.HasMany(adminUser => adminUser.RefreshTokens)
            .WithOne(refreshToken => refreshToken.AdminUser)
            .HasForeignKey(refreshToken => refreshToken.AdminUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
