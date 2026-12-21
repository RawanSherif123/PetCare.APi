namespace PetCare.Domain.Entities
{
    public class Conversation
    {
        public int ConversationId { get; set; }                    // conversation_id: INT IDENTITY, PK
        public int? ReportId { get; set; }                         // report_id: INT, FK -> Reports.report_id, NULL
        public int? PetId { get; set; }                            // pet_id: INT, FK -> Pets.pet_id, NULL
        public int InitiatorId { get; set; }                       // initiator_id: INT, FK -> Users.user_id, NOT NULL
        public int RecipientId { get; set; }                       // recipient_id: INT, FK -> Users.user_id, NOT NULL
        public DateTime CreatedAt { get; set; }                    // created_at: DATETIME2, NOT NULL

        public Report? Report { get; set; }
        public Pet? Pet { get; set; }
        public User Initiator { get; set; } = null!;
        public User Recipient { get; set; } = null!;
    }
}