namespace PetCare.DTOs;

public class AppointmentDTO
{
    public DateTime AppointmentDate { get; set; }
    public string? Notes { get; set; }
    public int PetId { get; set; }
    public int ServiceTypeId { get; set; }
}