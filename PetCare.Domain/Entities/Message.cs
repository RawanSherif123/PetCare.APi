namespace PetCare.Domain.Entities
{
    public class Message
    {
        public int MessageId { get; set; }                         // message_id: INT IDENTITY, PK
        public int ConversationId { get; set; }                    // conversation_id: INT, FK -> Conversations.conversation_id, NOT NULL
        public int SenderId { get; set; }                          // sender_id: INT, FK -> Users.user_id, NOT NULL
        public string? Text { get; set; }                          // text: NVARCHAR(MAX), NULL
        public string? ImageUrl { get; set; }                      // image_url: NVARCHAR(500), NULL
        public bool IsRead { get; set; }                           // is_read: BIT, NOT NULL, default 0
        public DateTime SentAt { get; set; }                       // sent_at: DATETIME2, NOT NULL

        public Conversation Conversation { get; set; } = null!;
        public User Sender { get; set; } = null!;
    }
}