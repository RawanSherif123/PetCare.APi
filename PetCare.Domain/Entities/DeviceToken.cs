using PetCare.Domain.Enums;

namespace PetCare.Domain.Entities
{
    public class DeviceToken
    {
        public int DeviceId { get; set; }                           // device_id: INT IDENTITY, PK
        public int UserId { get; set; }                             // user_id: INT, FK -> Users.user_id, NOT NULL
        public string FcmToken { get; set; } = string.Empty;        // fcm_token: NVARCHAR(300), UNIQUE, NOT NULL
        public DevicePlatform Platform { get; set; }                // platform: NVARCHAR(10), NOT NULL
        public DateTime UpdatedAt { get; set; }                     // updated_at: DATETIME2, NOT NULL

        public User User { get; set; } = null!;
    }
}