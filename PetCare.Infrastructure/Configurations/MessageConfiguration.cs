using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCare.Domain.Entities;

namespace PetCare.Infrastructure.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("Messages", t =>
            {
                t.HasCheckConstraint("CK_Messages_text_or_image",
                    "[text] IS NOT NULL OR [image_url] IS NOT NULL");
            });

            builder.HasKey(m => m.MessageId);

            builder.Property(m => m.MessageId)
                .HasColumnName("message_id");

            builder.Property(m => m.ConversationId)
                .HasColumnName("conversation_id")
                .IsRequired();

            builder.Property(m => m.SenderId)
                .HasColumnName("sender_id")
                .IsRequired();

            builder.Property(m => m.Text)
                .HasColumnName("text");

            builder.Property(m => m.ImageUrl)
                .HasColumnName("image_url")
                .HasMaxLength(500);

            builder.Property(m => m.IsRead)
                .HasColumnName("is_read")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(m => m.SentAt)
                .HasColumnName("sent_at")
                .HasColumnType("datetime2")
                .IsRequired();

            builder.HasIndex(m => new { m.ConversationId, m.SentAt })
                .HasDatabaseName("IX_Messages_conversation_id_sent_at");

            builder.HasOne(m => m.Conversation)
                .WithMany()
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}