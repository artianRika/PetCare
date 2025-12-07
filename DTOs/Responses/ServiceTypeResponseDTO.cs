namespace PetCare.DTOs.Responses;

public class ServiceTypeResponseDTO
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public List<AppointmentResponseDTO> Appointments { get; set; }
}