namespace PetCare.Domain.Entities;

public class ReportImage
{
    public int Id { get; set; }                       // image_id
    public int ReportId { get; set; }
    public string ImageUrl { get; set; } = null!;
    public byte[]? FeatureVector { get; set; }        // VARBINARY(MAX)
    public string? ModelVersion { get; set; }

    public Report Report { get; set; } = null!;
}