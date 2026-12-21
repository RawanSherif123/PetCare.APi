namespace PetCare.Domain.Entities
{
    public class EmergencyAlert
    {
        public int AlertId { get; set; }                           // alert_id: INT IDENTITY, PK
        public int EmergencyId { get; set; }                       // emergency_id: INT, FK -> EmergencyReports.emergency_id, NOT NULL
        public int OrgId { get; set; }                             // org_id: INT, FK -> Organizations.org_id, NOT NULL
        public bool IsSeen { get; set; }                           // is_seen: BIT, NOT NULL, default 0
        public DateTime SentAt { get; set; }                       // sent_at: DATETIME2, NOT NULL

        public EmergencyReport EmergencyReport { get; set; } = null!;
        public Organization Organization { get; set; } = null!;
    }
}