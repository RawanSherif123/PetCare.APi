using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations
{
    public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("Organizations", t =>
            {
                t.HasCheckConstraint("CK_Organizations_org_type",
                    "[org_type] IN ('Shelter','Vet')");
            });

            builder.HasKey(o => o.OrgId);

            builder.Property(o => o.OrgId)
                .HasColumnName("org_id");

            builder.Property(o => o.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            builder.HasIndex(o => o.UserId)
                .IsUnique()
                .HasDatabaseName("UQ_Organizations_user_id");

            builder.HasIndex(o => new { o.IsVerified, o.Latitude, o.Longitude })
                .HasDatabaseName("IX_Organizations_is_verified_lat_long");

            builder.Property(o => o.OrgType)
                .HasColumnName("org_type")
                .HasMaxLength(10)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(o => o.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(o => o.Address)
                .HasColumnName("address")
                .HasMaxLength(300);

            builder.Property(o => o.Latitude)
                .HasColumnName("latitude")
                .HasColumnType("decimal(9,6)")
                .IsRequired();

            builder.Property(o => o.Longitude)
                .HasColumnName("longitude")
                .HasColumnType("decimal(9,6)")
                .IsRequired();

            builder.Property(o => o.Phone)
                .HasColumnName("phone")
                .HasMaxLength(30);

            builder.Property(o => o.OpeningHours)
                .HasColumnName("opening_hours")
                .HasMaxLength(200);

            builder.Property(o => o.Services)
                .HasColumnName("services")
                .HasMaxLength(300);

            builder.Property(o => o.LicenceUrl)
                .HasColumnName("licence_url")
                .HasMaxLength(500);

            builder.Property(o => o.IsVerified)
                .HasColumnName("is_verified")
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasOne(o => o.User)
                .WithOne(u => u.Organization)
                .HasForeignKey<Organization>(o => o.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}