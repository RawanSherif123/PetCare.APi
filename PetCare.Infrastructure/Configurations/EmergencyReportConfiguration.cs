using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;
using PetCare.Domain.Enums;

namespace PetCare.Infrastructure.Configurations
{
    public class EmergencyReportConfiguration : IEntityTypeConfiguration<EmergencyReport>
    {
        public void Configure(EntityTypeBuilder<EmergencyReport> builder)
        {
            builder.ToTable("EmergencyReports", t =>
            {
                t.HasCheckConstraint("CK_EmergencyReports_status",
                    "[status] IN ('Pending','Responded','Resolved','NeedsFollowUp')");
            });

            builder.HasKey(e => e.EmergencyId);

            builder.Property(e => e.EmergencyId)
                .HasColumnName("emergency_id");

            builder.Property(e => e.ReporterId)
                .HasColumnName("reporter_id")
                .IsRequired();

            builder.Property(e => e.PhotoUrl)
                .HasColumnName("photo_url")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(e => e.Latitude)
                .HasColumnName("latitude")
                .HasColumnType("decimal(9,6)")
                .IsRequired();

            builder.Property(e => e.Longitude)
                .HasColumnName("longitude")
                .HasColumnType("decimal(9,6)")
                .IsRequired();

            builder.Property(e => e.Description)
                .HasColumnName("description")
                .HasMaxLength(1000);

            builder.Property(e => e.Status)
                .HasColumnName("status")
                .HasMaxLength(15)
                .HasConversion<string>()
                .HasDefaultValue(EmergencyStatus.Pending)
                .IsRequired();

            builder.Property(e => e.RespondingOrgId)
                .HasColumnName("responding_org_id");

            builder.Property(e => e.RespondedAt)
                .HasColumnName("responded_at")
                .HasColumnType("datetime2");

            builder.Property(e => e.ResolvedAt)
                .HasColumnName("resolved_at")
                .HasColumnType("datetime2");

            builder.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .IsRequired();

            builder.HasOne(e => e.Reporter)
                .WithMany()
                .HasForeignKey(e => e.ReporterId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.RespondingOrganization)
                .WithMany()
                .HasForeignKey(e => e.RespondingOrgId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}