using System.ComponentModel.DataAnnotations;

namespace PetCare.Data;

public class Appointment
{
    [Key]
    public int Id { get; set; }
    [Required]
    public DateTime AppointmentDate { get; set; }
    public string? Notes { get; set; }
    
    [Required]
    public int PetId { get; set; }
    public Pet? Pet { get; set; }
    
    [Required]
    public int ServiceTypeId { get; set; }
    public ServiceType? ServiceType { get; set; }
}
