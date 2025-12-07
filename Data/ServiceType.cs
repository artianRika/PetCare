using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PetCare.Data;

public class ServiceType
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    
    
    public ICollection<Appointment>? Appointments { get; set; }
}