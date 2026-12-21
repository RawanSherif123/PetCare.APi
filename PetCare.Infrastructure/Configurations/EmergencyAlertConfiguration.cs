using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations
{
    public class EmergencyAlertConfiguration : IEntityTypeConfiguration<EmergencyAlert>
    {
        public void Configure(EntityTypeBuilder<EmergencyAlert> builder)
        {
            builder.ToTable("EmergencyAlerts");

            builder.HasKey(a => a.AlertId);

            builder.Property(a => a.AlertId)
                .HasColumnName("alert_id");

            builder.Property(a => a.EmergencyId)
                .HasColumnName("emergency_id")
                .IsRequired();

            builder.Property(a => a.OrgId)
                .HasColumnName("org_id")
                .IsRequired();

            builder.Property(a => a.IsSeen)
                .HasColumnName("is_seen")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(a => a.SentAt)
                .HasColumnName("sent_at")
                .HasColumnType("datetime2")
                .IsRequired();

            builder.HasIndex(a => new { a.EmergencyId, a.OrgId })
                .IsUnique()
                .HasDatabaseName("UQ_EmergencyAlerts_emergency_id_org_id");

            builder.HasOne(a => a.EmergencyReport)
                .WithMany()
                .HasForeignKey(a => a.EmergencyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.Organization)
                .WithMany()
                .HasForeignKey(a => a.OrgId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}