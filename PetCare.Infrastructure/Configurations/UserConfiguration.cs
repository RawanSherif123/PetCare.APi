using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;
using PetCare.Domain.Enums;

namespace PetCare.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", t =>
            {
                t.HasCheckConstraint("CK_Users_role",
                    "[role] IN ('User','Shelter','VetClinic','Admin')");
                t.HasCheckConstraint("CK_Users_status",
                    "[status] IN ('Active','Suspended','Deleted')");
            });

            builder.HasKey(u => u.UserId);

            builder.Property(u => u.UserId)
                .HasColumnName("user_id");

            builder.Property(u => u.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(150)
                .IsRequired();

            builder.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("UQ_Users_email");

            builder.Property(u => u.Phone)
                .HasColumnName("phone")
                .HasMaxLength(30);

            builder.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(u => u.Role)
                .HasColumnName("role")
                .HasMaxLength(20)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(u => u.ProfileImage)
                .HasColumnName("profile_image")
                .HasMaxLength(500);

            builder.Property(u => u.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasConversion<string>()
                .HasDefaultValue(UserStatus.Active)
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()")
                .IsRequired();
        }
    }
}