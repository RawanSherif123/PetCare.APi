using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations
{
    public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
    {
        public void Configure(EntityTypeBuilder<Conversation> builder)
        {
            builder.ToTable("Conversations", t =>
            {
                t.HasCheckConstraint("CK_Conversations_report_or_pet",
                    "[report_id] IS NOT NULL OR [pet_id] IS NOT NULL");
            });

            builder.HasKey(c => c.ConversationId);

            builder.Property(c => c.ConversationId)
                .HasColumnName("conversation_id");

            builder.Property(c => c.ReportId)
                .HasColumnName("report_id");

            builder.Property(c => c.PetId)
                .HasColumnName("pet_id");

            builder.Property(c => c.InitiatorId)
                .HasColumnName("initiator_id")
                .IsRequired();

            builder.Property(c => c.RecipientId)
                .HasColumnName("recipient_id")
                .IsRequired();

            builder.Property(c => c.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .IsRequired();

            builder.HasIndex(c => new { c.ReportId, c.InitiatorId, c.RecipientId })
                .IsUnique()
                .HasDatabaseName("UQ_Conversations_report_initiator_recipient");

            builder.HasOne(c => c.Report)
                .WithMany()
                .HasForeignKey(c => c.ReportId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Pet)
                .WithMany()
                .HasForeignKey(c => c.PetId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Initiator)
                .WithMany()
                .HasForeignKey(c => c.InitiatorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Recipient)
                .WithMany()
                .HasForeignKey(c => c.RecipientId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}