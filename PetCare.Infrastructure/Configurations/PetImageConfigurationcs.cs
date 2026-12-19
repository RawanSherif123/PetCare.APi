using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations;

public class PetImageConfiguration : IEntityTypeConfiguration<PetImage>
{
    public void Configure(EntityTypeBuilder<PetImage> b)
    {
        b.ToTable("PetImages");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("image_id");
        b.Property(x => x.PetId).HasColumnName("pet_id");
        b.Property(x => x.ImageUrl).HasColumnName("image_url").IsRequired().HasMaxLength(500);

        b.HasIndex(x => x.PetId);

        b.HasOne(x => x.Pet).WithMany(p => p.Images)
            .HasForeignKey(x => x.PetId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}