namespace PetCare.Domain.Entities
{
    public class RefreshToken
    {
        public int TokenId { get; set; }                          // token_id: INT IDENTITY, PK
        public int UserId { get; set; }                           // user_id: INT, FK -> Users.user_id, NOT NULL
        public string TokenHash { get; set; } = string.Empty;     // token_hash: NVARCHAR(255), NOT NULL
        public DateTime ExpiresAt { get; set; }                   // expires_at: DATETIME2, NOT NULL
        public DateTime? RevokedAt { get; set; }                  // revoked_at: DATETIME2, NULL
        public DateTime CreatedAt { get; set; }                   // created_at: DATETIME2, NOT NULL

        public User User { get; set; } = null!;                   // navigation to the owner
    }
}