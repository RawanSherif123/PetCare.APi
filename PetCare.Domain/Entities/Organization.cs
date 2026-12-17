using PetCare.Domain.Enums;

namespace PetCare.Domain.Entities
{
    public class Organization
    {
        public int OrgId { get; set; }                              // org_id: INT IDENTITY, PK
        public int UserId { get; set; }                             // user_id: INT, FK -> Users.user_id, UNIQUE, NOT NULL
        public OrgType OrgType { get; set; }                        // org_type: NVARCHAR(10), NOT NULL
        public string Name { get; set; } = string.Empty;            // name: NVARCHAR(150), NOT NULL
        public string? Address { get; set; }                        // address: NVARCHAR(300), NULL
        public decimal Latitude { get; set; }                       // latitude: DECIMAL(9,6), NOT NULL
        public decimal Longitude { get; set; }                      // longitude: DECIMAL(9,6), NOT NULL
        public string? Phone { get; set; }                          // phone: NVARCHAR(30), NULL
        public string? OpeningHours { get; set; }                   // opening_hours: NVARCHAR(200), NULL
        public string? Services { get; set; }                       // services: NVARCHAR(300), NULL
        public string? LicenceUrl { get; set; }                     // licence_url: NVARCHAR(500), NULL
        public bool IsVerified { get; set; }                        // is_verified: BIT, NOT NULL, default 0

        public User User { get; set; } = null!;
    }
}