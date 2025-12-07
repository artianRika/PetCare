using PetCare.Data;

namespace PetCare.DTOs.Responses;

public class AppointmentResponseDTO
{
    public int Id { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? Notes { get; set; }
    public int PetId { get; set; }
    public int ServiceTypeId { get; set; }
    public ServiceTypeResponseDTO? ServiceType { get; set; }
}