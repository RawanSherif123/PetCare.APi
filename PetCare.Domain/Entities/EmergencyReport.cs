using PetCare.Domain.Enums;

namespace PetCare.Domain.Entities
{
    public class EmergencyReport
    {
        public int EmergencyId { get; set; }                       // emergency_id: INT IDENTITY, PK
        public int ReporterId { get; set; }                        // reporter_id: INT, FK -> Users.user_id, NOT NULL
        public string PhotoUrl { get; set; } = string.Empty;       // photo_url: NVARCHAR(500), NOT NULL
        public decimal Latitude { get; set; }                      // latitude: DECIMAL(9,6), NOT NULL
        public decimal Longitude { get; set; }                     // longitude: DECIMAL(9,6), NOT NULL
        public string? Description { get; set; }                   // description: NVARCHAR(1000), NULL
        public EmergencyStatus Status { get; set; } = EmergencyStatus.Pending; // status: NVARCHAR(15), NOT NULL, default 'Pending'
        public int? RespondingOrgId { get; set; }                  // responding_org_id: INT, FK -> Organizations.org_id, NULL
        public DateTime? RespondedAt { get; set; }                 // responded_at: DATETIME2, NULL
        public DateTime? ResolvedAt { get; set; }                  // resolved_at: DATETIME2, NULL
        public DateTime CreatedAt { get; set; }                    // created_at: DATETIME2, NOT NULL

        public User Reporter { get; set; } = null!;
        public Organization? RespondingOrganization { get; set; }
    }
}