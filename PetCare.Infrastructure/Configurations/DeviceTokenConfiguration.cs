using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations
{
    public class DeviceTokenConfiguration : IEntityTypeConfiguration<DeviceToken>
    {
        public void Configure(EntityTypeBuilder<DeviceToken> builder)
        {
            builder.ToTable("DeviceTokens", t =>
            {
                t.HasCheckConstraint("CK_DeviceTokens_platform",
                    "[platform] IN ('Android','iOS')");
            });

            builder.HasKey(d => d.DeviceId);

            builder.Property(d => d.DeviceId)
                .HasColumnName("device_id");

            builder.Property(d => d.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            builder.Property(d => d.FcmToken)
                .HasColumnName("fcm_token")
                .HasMaxLength(300)
                .IsRequired();

            builder.HasIndex(d => d.FcmToken)
                .IsUnique()
                .HasDatabaseName("UQ_DeviceTokens_fcm_token");

            builder.Property(d => d.Platform)
                .HasColumnName("platform")
                .HasMaxLength(10)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(d => d.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("datetime2")
                .IsRequired();

            builder.HasOne(d => d.User)
                .WithMany(u => u.DeviceTokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}