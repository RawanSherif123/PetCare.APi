using PetCare.Domain.Enums;

namespace PetCare.Domain.Entities
{
    public class Notification
    {
        public int NotificationId { get; set; }                    // notification_id: INT IDENTITY, PK
        public int UserId { get; set; }                            // user_id: INT, FK -> Users.user_id, NOT NULL
        public NotificationType Type { get; set; }                 // type: NVARCHAR(30), NOT NULL
        public string? RefType { get; set; }                       // ref_type: NVARCHAR(30), NULL
        public int? RefId { get; set; }                            // ref_id: INT, NULL (no FK: polymorphic)
        public string Content { get; set; } = string.Empty;        // content: NVARCHAR(500), NOT NULL
        public bool IsRead { get; set; }                           // is_read: BIT, NOT NULL, default 0
        public DateTime CreatedAt { get; set; }                    // created_at: DATETIME2, NOT NULL

        public User User { get; set; } = null!;
    }
}