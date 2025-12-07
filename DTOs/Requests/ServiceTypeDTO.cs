namespace PetCare.DTOs;

public class ServiceTypeDTO
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public List<AppointmentDTO> Appointments { get; set; }
}