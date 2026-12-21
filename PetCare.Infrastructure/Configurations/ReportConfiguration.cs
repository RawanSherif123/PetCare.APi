using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;
using PetCare.Domain.Enums;

namespace PetCare.Infrastructure.Configurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> b)
    {
        b.ToTable("Reports", t =>
        {
            t.HasCheckConstraint("CK_Reports_report_type", "[report_type] IN ('Lost','Rescued')");
            t.HasCheckConstraint("CK_Reports_species", "[species] IN ('Cat','Dog')");
            t.HasCheckConstraint("CK_Reports_status",
                "[status] IN ('Open','NeedsPhoto','Reunited','Closed','Removed')");
            t.HasCheckConstraint("CK_Reports_rescued_has_no_pet",
                     "[report_type] <> 'Rescued' OR [pet_id] IS NULL");
        });

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("report_id");
        b.Property(x => x.ReporterId).HasColumnName("reporter_id");
        b.Property(x => x.PetId).HasColumnName("pet_id");

        // TPH: report_type هو الـ discriminator
        b.HasDiscriminator<ReportType>("report_type")
            .HasValue<LostReport>(ReportType.Lost)
            .HasValue<RescueReport>(ReportType.Rescued);
        b.Property<ReportType>("report_type").HasConversion<string>().HasMaxLength(10);

        b.Property(x => x.Species).HasColumnName("species").HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.Breed).HasColumnName("breed").HasMaxLength(100);
        b.Property(x => x.Color).HasColumnName("color").HasMaxLength(60);
        b.Property(x => x.Gender).HasColumnName("gender").HasMaxLength(10);
        b.Property(x => x.DistinctiveMarks).HasColumnName("distinctive_marks").HasMaxLength(300);
        b.Property(x => x.Description).HasColumnName("description").HasMaxLength(1000);
        b.Property(x => x.Latitude).HasColumnName("latitude").HasPrecision(9, 6);
        b.Property(x => x.Longitude).HasColumnName("longitude").HasPrecision(9, 6);
        b.Property(x => x.Address).HasColumnName("address").HasMaxLength(300);
        b.Property(x => x.EventDate).HasColumnName("event_date");
        b.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20)
            .HasDefaultValue(ReportStatus.Open);
        b.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("SYSUTCDATETIME()");

        b.HasOne(x => x.Reporter).WithMany()
            .HasForeignKey(x => x.ReporterId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Pet).WithMany(p => p.Reports)
            .HasForeignKey(x => x.PetId)
            .OnDelete(DeleteBehavior.NoAction);

        // فهرس للبحث عن المرشحين في الـ matching
        b.HasIndex("Status", "report_type", "Species");
        b.HasIndex(x => new { x.Latitude, x.Longitude });
    }
}