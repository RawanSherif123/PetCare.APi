using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations;

public class ReportImageConfiguration : IEntityTypeConfiguration<ReportImage>
{
    public void Configure(EntityTypeBuilder<ReportImage> b)
    {
        b.ToTable("ReportImages");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("image_id");
        b.Property(x => x.ReportId).HasColumnName("report_id");
        b.Property(x => x.ImageUrl).HasColumnName("image_url").IsRequired().HasMaxLength(500);
        b.Property(x => x.FeatureVector).HasColumnName("feature_vector").HasColumnType("varbinary(max)");
        b.Property(x => x.ModelVersion).HasColumnName("model_version").HasMaxLength(50);

        b.HasIndex(x => x.ReportId);

        b.HasOne(x => x.Report).WithMany(r => r.Images)
            .HasForeignKey(x => x.ReportId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}