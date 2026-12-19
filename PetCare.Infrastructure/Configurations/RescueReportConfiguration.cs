using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations;

public class RescueReportConfiguration : IEntityTypeConfiguration<RescueReport>
{
    public void Configure(EntityTypeBuilder<RescueReport> b)
    {
        b.Property(x => x.CurrentCareLocation)
            .HasColumnName("current_care_location")
            .HasMaxLength(300);
    }
}