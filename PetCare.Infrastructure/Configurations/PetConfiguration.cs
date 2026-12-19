using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;
using PetCare.Domain.Enums;

namespace PetCare.Infrastructure.Configurations;

public class PetConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(EntityTypeBuilder<Pet> b)
    {
        b.ToTable("Pets", t =>
        {
            t.HasCheckConstraint("CK_Pets_species", "[species] IN ('Cat','Dog')");
            t.HasCheckConstraint("CK_Pets_status", "[status] IN ('Home','Lost','ForAdoption','Adopted')");
        });

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("pet_id");
        b.Property(x => x.OwnerId).HasColumnName("owner_id");
        b.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(100);
        b.Property(x => x.Species).HasColumnName("species").HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.Breed).HasColumnName("breed").HasMaxLength(100);
        b.Property(x => x.Color).HasColumnName("color").HasMaxLength(60);
        b.Property(x => x.Gender).HasColumnName("gender").HasMaxLength(10);
        b.Property(x => x.Age).HasColumnName("age");
        b.Property(x => x.DistinctiveMarks).HasColumnName("distinctive_marks").HasMaxLength(300);
        b.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20)
            .HasDefaultValue(PetStatus.Home);

        b.HasOne(x => x.Owner).WithMany()
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}