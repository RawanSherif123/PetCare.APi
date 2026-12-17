using PetCare.Domain.Enums;

namespace PetCare.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }                         // user_id: INT IDENTITY, PK
        public string FullName { get; set; } = string.Empty;    // full_name: NVARCHAR(100), NOT NULL
        public string Email { get; set; } = string.Empty;       // email: NVARCHAR(150), UNIQUE, NOT NULL
        public string? Phone { get; set; }                      // phone: NVARCHAR(30), NULL
        public string PasswordHash { get; set; } = string.Empty;// password_hash: NVARCHAR(255), NOT NULL
        public UserRole Role { get; set; }                      // role: NVARCHAR(20), NOT NULL
        public string? ProfileImage { get; set; }               // profile_image: NVARCHAR(500), NULL
        public UserStatus Status { get; set; } = UserStatus.Active; // status: NVARCHAR(20), NOT NULL, default 'Active'
        public DateTime CreatedAt { get; set; }                 // created_at: DATETIME2, NOT NULL, default SYSUTCDATETIME()
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();
        public Organization? Organization { get; set; }
    }
}