namespace PetCare.DTOs;

public class PetRequestDTO
{
    public string Name { get; set; }
    public string Species { get; set; }
    public string? Breed { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string OwnerName { get; set; }
    public string OwnerPhone { get; set; }
}