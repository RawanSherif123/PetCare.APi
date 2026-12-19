using PetCare.Domain.Enums;

namespace PetCare.Domain.Entities;

public abstract class Report
{
    public int Id { get; set; }                       // report_id
    public int ReporterId { get; set; }               // reporter_id -> Users
    public int? PetId { get; set; }                   // للـ Lost بس لو الحيوان مسجل
    public Species Species { get; set; }
    public string? Breed { get; set; }
    public string? Color { get; set; }
    public string? Gender { get; set; }
    public string? DistinctiveMarks { get; set; }
    public string? Description { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? Address { get; set; }
    public DateOnly EventDate { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User Reporter { get; set; } = null!;
    public Pet? Pet { get; set; }
    public ICollection<ReportImage> Images { get; set; } = new List<ReportImage>();
}