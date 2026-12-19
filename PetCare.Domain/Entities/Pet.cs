using PetCare.Domain.Enums;

namespace PetCare.Domain.Entities;

public class Pet
{
    public int Id { get; set; }                       // pet_id
    public int OwnerId { get; set; }                  // owner_id -> Users
    public string Name { get; set; } = null!;
    public Species Species { get; set; }
    public string? Breed { get; set; }
    public string? Color { get; set; }
    public string? Gender { get; set; }
    public int? Age { get; set; }
    public string? DistinctiveMarks { get; set; }
    public PetStatus Status { get; set; } = PetStatus.Home;

    public User Owner { get; set; } = null!;
    public ICollection<PetImage> Images { get; set; } = new List<PetImage>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
}