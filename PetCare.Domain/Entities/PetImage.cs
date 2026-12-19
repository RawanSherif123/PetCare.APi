namespace PetCare.Domain.Entities;

public class PetImage
{
    public int Id { get; set; }                       // image_id
    public int PetId { get; set; }
    public string ImageUrl { get; set; } = null!;

    public Pet Pet { get; set; } = null!;
}