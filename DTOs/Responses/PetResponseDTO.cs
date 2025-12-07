namespace PetCare.DTOs.Responses;

public class PetResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Species { get; set; }
    public string? Breed { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string OwnerName { get; set; }
    public string OwnerPhone { get; set; }
    
    public List<AppointmentDTO>? Appointments { get; set; }
}