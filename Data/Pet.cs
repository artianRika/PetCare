using System.ComponentModel.DataAnnotations;

namespace PetCare.Data;

public class Pet
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Species { get; set; }
    [Required]
    public string? Breed { get; set; }
    public DateTime? DateOfBirth { get; set; }
    [Required]
    public string OwnerName { get; set; }
    [Required]
    public string OwnerPhone { get; set; }
    
    public ICollection<Appointment>? Appointments { get; set; }
}